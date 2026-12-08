// Question pictures for the tests of layout/question.js and for looking at them: consistent hashing, a URL shortener, and
// one with long words. Typed numbers are fine here; a catalog figure takes them from its estimates and given block.

const net = (id, nodes, edges, reveal) => ({
  format: 1,
  made: "writer",
  id,
  form: "network",
  title: "The question",
  caption: "Who asks, the unknown, and what it serves",
  reveal,
  network: { style: "flow", direction: "across", nodes, edges },
});

const STAGES = [
  { id: "ask", role: "setup", label: "who asks, and what the system must do" },
  { id: "change", role: "setup", label: "what changes" },
];

export const HASHING = net(
  "question",
  [
    { id: "callers", kind: "many", label: "Calling services", note: "2,000 of them", reveal: "ask" },
    { id: "unknown", kind: "unknown", label: "?", note: "which server holds it?", reveal: "ask" },
    { id: "servers", kind: "many", label: "Cache servers", note: "100 today", reveal: "ask" },
    { id: "joins", kind: "event", label: "+10 join at a busy hour", tone: "good", reveal: "change" },
    { id: "dies", kind: "event", label: "one dies", tone: "bad", reveal: "change" },
    { id: "lookups", kind: "chip", label: "10M", note: "lookups a second", reveal: "ask" },
    { id: "count", kind: "chip", label: "100", note: "cache servers", reveal: "ask" },
    { id: "batch", kind: "chip", label: "+10", note: "join at once", reveal: "change" },
    { id: "moves", kind: "chip", label: "few", note: "keys may move", reveal: "change" },
  ],
  [
    { from: "callers", to: "unknown", label: "a key", reveal: "ask" },
    { from: "unknown", to: "servers", reveal: "ask" },
    { from: "joins", to: "servers", reveal: "change" },
    { from: "dies", to: "servers", reveal: "change" },
  ],
  STAGES,
);

export const SHORTENER = net(
  "question",
  [
    { id: "maker", kind: "person", label: "Ana", note: "makes a link", reveal: "ask" },
    { id: "visitor", kind: "person", label: "anyone", note: "opens it", reveal: "ask" },
    { id: "unknown", kind: "unknown", note: "short link service", reveal: "ask" },
    { id: "short", kind: "link", label: "sho.rt/x7Kq", reveal: "ask" },
    { id: "page", kind: "page", label: "the original page", reveal: "ask" },
    { id: "made", kind: "chip", label: "100M", note: "new links a day", reveal: "ask" },
    { id: "opens", kind: "chip", label: "100", note: "opens per link", reveal: "ask" },
    { id: "kept", kind: "chip", label: "5 years", note: "links kept", reveal: "ask" },
    { id: "fast", kind: "chip", label: "fast", note: "a visit feels instant", reveal: "ask" },
  ],
  [
    { id: "long", from: "maker", to: "unknown", label: "a long address", reveal: "ask" },
    { id: "open", from: "visitor", to: "unknown", label: "opens the link", reveal: "ask" },
    { id: "gives", from: "unknown", to: "short", label: "a short link", reveal: "ask" },
    { id: "sends", from: "unknown", to: "page", label: "sends them on", reveal: "ask" },
  ],
  [{ id: "ask", role: "setup", label: "who asks, and what the system must do" }],
);

/** Every part with long words: the layout wraps them and still fits a reading page. */
export const LONG = net(
  "question",
  [
    { id: "callers", kind: "many", label: "Thousands of calling services in every region", note: "each one asks many times a second", reveal: "ask" },
    { id: "admins", kind: "person", label: "An operator on call tonight", note: "adds and removes machines", reveal: "ask" },
    { id: "unknown", kind: "unknown", note: "which of the many servers should hold this particular key right now?", reveal: "ask" },
    { id: "servers", kind: "many", label: "A large fleet of cache servers", note: "spread over three data centres", reveal: "ask" },
    { id: "joins", kind: "event", label: "a whole rack of new servers joins at the busiest hour of the day", note: "only a few keys may move", tone: "good", reveal: "change" },
    { id: "dies", kind: "event", label: "one server dies without any warning", tone: "bad", reveal: "change" },
    { id: "lookups", kind: "chip", label: "10,000,000", note: "lookups every second at the peak", reveal: "ask" },
    { id: "count", kind: "chip", label: "100", note: "cache servers today, more next year", reveal: "ask" },
    { id: "batch", kind: "chip", label: "+10", note: "join at once", reveal: "change" },
    { id: "moves", kind: "chip", label: "a few", note: "keys may move when one joins", reveal: "change" },
    { id: "ttl", kind: "chip", label: "1 hour", note: "a key lives at most", reveal: "change" },
  ],
  [
    { from: "callers", to: "unknown", label: "a key to look up, sent with every request", reveal: "ask" },
    { from: "admins", to: "unknown", label: "the list of servers", reveal: "ask" },
    { from: "unknown", to: "servers", label: "the one server that holds it", reveal: "ask" },
    { from: "joins", to: "servers", reveal: "change" },
    { from: "dies", to: "servers", reveal: "change" },
  ],
  STAGES,
);
