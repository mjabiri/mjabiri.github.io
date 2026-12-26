// Motion only runs for visitors who haven't asked for reduced motion.
// Without this script the page still shows everything.
if (window.gsap && window.ScrollTrigger) {
  gsap.registerPlugin(ScrollTrigger);

  gsap.matchMedia().add("(prefers-reduced-motion: no-preference)", () => {
    // Opening: name, then role, then brief
    gsap.timeline({ defaults: { ease: "power3.out" } })
      .from(".line > span", { yPercent: 110, duration: 0.7, stagger: 0.1 })
      .from(".role", { y: 20, autoAlpha: 0, duration: 0.45 }, 0.45)
      .from(".brief", { y: 20, autoAlpha: 0, duration: 0.45 }, 0.6);

    // Cards rise into place once as you scroll to them
    gsap.utils.toArray(".card").forEach(card => {
      gsap.from(card, {
        y: 70,
        duration: 0.8,
        ease: "power3.out",
        scrollTrigger: { trigger: card, start: "top 95%", once: true }
      });
    });
  });
}
