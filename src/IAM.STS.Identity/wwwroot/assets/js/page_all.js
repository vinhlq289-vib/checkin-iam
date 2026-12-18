/*!
 * funtap-thuynt
 * 
 * 
 * @author thuynt
 * @version 2.0.0
 * Copyright 2021. MIT licensed.
 */$(document).ready(function () {
  var Swipes = new Swiper('.swiper-container', {
    loop: true,
    autoplay: false,
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev'
    },
    pagination: {
      el: '.swiper-pagination',
      clickable: true
    }
  });
  $("#btn-change-login").click(function () {
    $(".login-action").toggleClass("toggle-login");
    $(".main-login").toggleClass("toggle-login");
  });
});

function toggleLanguage(language) {
  let description = document.getElementById("name-lang");

  if (language === "Vietnam") {
    description.innerHTML = "Việt Nam";
    $("#icon-lang").removeClass("lang-en");
    $("#icon-lang").addClass("lang-vi");
  } else {
    description.innerHTML = "English";
    $("#icon-lang").removeClass("lang-vi");
    $("#icon-lang").addClass("lang-en");
  }
}