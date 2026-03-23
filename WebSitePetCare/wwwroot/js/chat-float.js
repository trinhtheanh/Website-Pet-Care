// Chat Floating Button Script
$(document).ready(function () {
  $("#chat-float-btn").on("click", function () {
    $("#chat-float-menu").fadeToggle(200);
  });
  $(document).on("click", function (e) {
    if (!$(e.target).closest("#chat-float-btn, #chat-float-menu").length) {
      $("#chat-float-menu").fadeOut(200);
    }
  });
});
