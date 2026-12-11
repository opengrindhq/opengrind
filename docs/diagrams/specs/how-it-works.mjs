// The README's first picture: where questions and company facts go, and what runs on your computer.
export default {
  title: 'How OpenGrind works',
  size: [1060, 600],
  zones: [
    { id: 'github', x: 10, y: 60, w: 238, h: 210, label: 'GitHub', tone: 'violet' },
    { id: 'cloud', x: 540, y: 60, w: 230, h: 525, label: 'Cloudflare, free plan', tone: 'orange' },
    { id: 'you', x: 820, y: 60, w: 232, h: 340, label: 'Your computer', tone: 'green' },
  ],
  boxes: [
    { id: 'catalog', x: 24, y: 110, w: 210, h: 130, tone: 'violet', title: 'catalog/', lines: ['questions, tests,', 'solutions, lists'] },
    { id: 'facts', x: 24, y: 320, w: 210, h: 110, tone: 'grey', title: 'Company facts', lines: ['counts, dates, tags', 'from the maintainers'] },
    { id: 'publisher', x: 300, y: 140, w: 180, h: 120, tone: 'blue', title: 'Publisher', lines: ['checks, builds,', 'signs, uploads'] },
    { id: 'files', x: 560, y: 110, w: 190, h: 130, tone: 'orange', shape: 'db', title: 'Files', lines: ['signed pointer', '+ data shards'] },
    { id: 'api', x: 560, y: 300, w: 190, h: 110, tone: 'orange', title: 'API', lines: ['sign-in, posts, taps,', 'flags and matching'] },
    { id: 'db', x: 560, y: 455, w: 190, h: 110, tone: 'orange', shape: 'db', title: 'Community DB', lines: ['what people share'] },
    { id: 'app', x: 834, y: 100, w: 206, h: 280, tone: 'green', title: 'OpenGrind app', lineSize: 16,
      lines: ['Mac, Windows and Linux', '', 'catalog.db: all pages', 'user.db: your progress', 'runs your code', 'listens and speaks'] },
    { id: 'ai', x: 834, y: 455, w: 206, h: 120, tone: 'pink', title: 'AI model', lineSize: 16, lines: ['your own key,', 'a local model,', 'or the OpenGrind plan'] },
  ],
  arrows: [
    { from: 'catalog', to: 'publisher', fromSide: 'r+15', toSide: 'l-10', label: 'merged', dy: -16 },
    { from: 'facts', to: 'publisher', fromSide: 'r', toSide: 'l+40' },
    { from: 'publisher', to: 'files', fromSide: 'r-10', toSide: 'l+15', label: 'uploads', dy: -16 },
    { from: 'files', to: 'app', fromSide: 'r', toSide: 'l-65', label: 'updates', dy: -16 },
    { from: 'app', to: 'api', fromSide: 'l+100', toSide: 'r', label: 'shares', dy: 18 },
    { from: 'api', to: 'db', fromSide: 'b', toSide: 't' },
    { from: 'db', to: 'publisher', fromSide: 'l', toSide: 'b', via: [[390, 510]], label: 'posts, counts', labelAt: 0, dy: -16 },
    { from: 'app', to: 'ai', fromSide: 'b', toSide: 't', both: true },
  ],
  notes: [
    { x: 24, y: 482, text: 'Pages open from catalog.db on your\ncomputer. The network is only for\nupdates and what you share.' },
  ],
};
