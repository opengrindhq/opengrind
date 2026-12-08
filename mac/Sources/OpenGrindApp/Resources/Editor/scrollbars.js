(()=>{var R=Object.freeze({setTimeout:(o,t)=>setTimeout(o,t),clearTimeout:o=>clearTimeout(o)}),y=Object.freeze({lingerMs:1e3,edgePx:16}),z=Object.freeze({scroller:"opengrind-scroller",scrolling:"opengrind-scrolling",near:"opengrind-scroll-edge"}),m="data-opengrind-scrollbars",{scroller:b,scrolling:v,near:f}=z,T="--opengrind-scrollbar-ink: 20 24 52; --opengrind-scrollbar-alpha: 0.26; --opengrind-scrollbar-alpha-hover: 0.44;",$="--opengrind-scrollbar-ink: 255 255 255; --opengrind-scrollbar-alpha: 0.24; --opengrind-scrollbar-alpha-hover: 0.42;",M=`
@property --opengrind-scrollbar-shown { syntax: "<number>"; inherits: true; initial-value: 0; }
:root { ${T} }
@media (prefers-color-scheme: dark) { :root { ${$} } }
:root[data-theme="light"] { ${T} }
:root[data-theme="dark"] { ${$} }
* { --opengrind-scrollbar-shown: 0; }
.${b} { transition: --opengrind-scrollbar-shown 0.3s ease-in; }
.${b}.${v}, .${b}.${f}, :root[${m}="always"], :root[${m}="always"] * {
  --opengrind-scrollbar-shown: 1; transition-duration: 0.1s;
}
::-webkit-scrollbar { width: 10px; height: 10px; background: transparent; }
::-webkit-scrollbar-track, ::-webkit-scrollbar-corner { background: transparent; }
::-webkit-scrollbar-thumb {
  min-height: 28px; min-width: 28px; border: 2px solid transparent; border-radius: 5px; background-clip: padding-box;
  background-color: rgb(var(--opengrind-scrollbar-ink) / calc(var(--opengrind-scrollbar-alpha) * var(--opengrind-scrollbar-shown)));
}
::-webkit-scrollbar-thumb:hover, ::-webkit-scrollbar-thumb:active {
  border-width: 1px;
  background-color: rgb(var(--opengrind-scrollbar-ink) / calc(var(--opengrind-scrollbar-alpha-hover) * var(--opengrind-scrollbar-shown)));
}
`;function O(o,t,l,s,r=y.edgePx){return t<o.left||t>o.right||l<o.top||l>o.bottom?!1:s.vertical&&o.right-t<=r||s.horizontal&&o.bottom-l<=r}function B(o,t,l){let s=t.scrollHeight>t.clientHeight+1,r=t.scrollWidth>t.clientWidth+1;if(l||!s&&!r)return{vertical:s,horizontal:r};let n=o.getComputedStyle(t),c=a=>a==="auto"||a==="scroll";return{vertical:s&&c(n.overflowY),horizontal:r&&c(n.overflowX)}}function A(o,{always:t=!1,clock:l=R,timing:s=y}={}){let r=o.document,n=r.documentElement,c=r.createElement("style");c.textContent=M,(r.head??n).append(c),t&&n.setAttribute(m,"always");let a=new Map,w=e=>{e.classList.add(b,v),l.clearTimeout(a.get(e)),a.set(e,l.setTimeout(()=>{a.delete(e),e.classList.remove(v)},s.lingerMs))},k=e=>{let g=e.target===r?r.scrollingElement??n:e.target;g?.classList&&w(g)},d=null,L=e=>{e!==d&&(d&&(d.classList.remove(f),w(d)),d=e,d?.classList.add(b,f))},x=e=>{let g=null;for(let i=e.target;i&&i.nodeType===1;i=i.parentElement){let u=i===n||i===r.body,S=u?r.scrollingElement??n:i,h=B(o,S,u);if(h.vertical||h.horizontal){let C=u?{left:0,top:0,right:o.innerWidth,bottom:o.innerHeight}:i.getBoundingClientRect();if(O(C,e.clientX,e.clientY,h,s.edgePx)){g=S;break}}if(u)break}L(g)},E=()=>L(null),p={capture:!0,passive:!0};return r.addEventListener("scroll",k,p),r.addEventListener("mousemove",x,p),n.addEventListener("mouseleave",E,p),{dispose(){r.removeEventListener("scroll",k,p),r.removeEventListener("mousemove",x,p),n.removeEventListener("mouseleave",E,p);for(let e of a.values())l.clearTimeout(e);a.clear(),c.remove()}}}A(window,window.opengrindScrollbars??{});})();
