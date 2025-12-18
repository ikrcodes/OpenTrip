    // use window.load to wait images
    $(window).on('load', function () {
        var $body = $(".card-body");
    var $wrapper = $(".card-wrapper");
    var cardWidth = $(".card-item").outerWidth(true); // still okay for step fallback
    // Better: measure first card real width (without gap) and read gap separately
    var firstRect = $(".card-item").get(0).getBoundingClientRect();
    var gap = parseInt($body.css('gap')) || 0;
    var step = Math.round(firstRect.width + gap);

    // robust total width and wrapper
    var totalWidth = $body.get(0).scrollWidth;
    var wrapperWidth = $wrapper.innerWidth();
    var maxTranslate = Math.max(0, totalWidth - wrapperWidth);

    // rest of your existing logic uses 'step' and 'maxTranslate'...
    var current = 0;
    $("#btn-right").click(function () {
        current += step;
            if (current > maxTranslate) current = maxTranslate;
    $(".card-body").css("transform", `translateX(-${current}px)`);
        });
    $("#btn-left").click(function () {
        current -= step;
    if (current < 0) current = 0;
    $(".card-body").css("transform", `translateX(-${current}px)`);
        });

    });

