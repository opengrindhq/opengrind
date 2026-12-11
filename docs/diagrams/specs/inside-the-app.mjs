// Inside the app: the same parts in all three apps, and what all read from shared/ and formats/.
export default {
  title: 'Inside the app: three apps, one design',
  size: [1000, 660],
  zones: [
    { id: 'logic', x: 20, y: 160, w: 960, h: 275, label: 'The same parts in all three apps: Swift on Mac, C# on Windows & Linux', tone: 'violet' },
  ],
  boxes: [
    { id: 'mac', x: 20, y: 30, w: 300, h: 86, tone: 'blue', title: 'Mac screens', lines: ['SwiftUI, in mac/'] },
    { id: 'win', x: 350, y: 30, w: 300, h: 86, tone: 'cyan', title: 'Windows screens', lines: ['WinUI 3, in windows/'] },
    { id: 'lin', x: 680, y: 30, w: 300, h: 86, tone: 'green', title: 'Linux screens', lines: ['Avalonia, in linux/'] },
    { id: 'session', x: 30, y: 210, w: 220, h: 95, tone: 'violet', title: 'Session', lineSize: 16, lines: ['wires the parts into', 'a lesson or interview'] },
    { id: 'core', x: 270, y: 210, w: 220, h: 95, tone: 'violet', title: 'Core', lineSize: 16, lines: ['the engine: turns,', 'stages, board, rules'] },
    { id: 'llm', x: 510, y: 210, w: 220, h: 95, tone: 'violet', title: 'LLM', lineSize: 16, lines: ['talker, thinker,', 'drawer, report writer'] },
    { id: 'dossier', x: 750, y: 210, w: 220, h: 95, tone: 'violet', title: 'Dossier', lineSize: 16, lines: ['prepares a brief', 'for each question'] },
    { id: 'speech', x: 150, y: 325, w: 220, h: 95, tone: 'violet', title: 'Speech', lineSize: 16, lines: ['listens and speaks,', 'on your computer'] },
    { id: 'runner', x: 390, y: 325, w: 220, h: 95, tone: 'violet', title: 'Runner', lineSize: 16, lines: ['runs your code', 'in a sandbox'] },
    { id: 'data', x: 630, y: 325, w: 220, h: 95, tone: 'violet', title: 'Data', lineSize: 16, lines: ['catalog.db, user.db,', 'updates'] },
    { id: 'shared', x: 120, y: 480, w: 340, h: 95, tone: 'yellow', title: 'shared/', lines: ['themes, prompts, web pages,', 'recorded test cases, the tour'] },
    { id: 'formats', x: 540, y: 480, w: 340, h: 95, tone: 'yellow', title: 'formats/', lines: ['file formats and', 'the API contract'] },
  ],
  arrows: [
    { from: 'mac', to: 'logic', fromSide: 'b', toSide: 't-330' },
    { from: 'win', to: 'logic', fromSide: 'b', toSide: 't' },
    { from: 'lin', to: 'logic', fromSide: 'b', toSide: 't+330' },
    { from: 'shared', to: 'logic', fromSide: 't', toSide: 'b-210', label: 'all apps read', dy: 0 },
    { from: 'formats', to: 'logic', fromSide: 't', toSide: 'b+210', label: 'all apps read', dy: 0 },
  ],
  notes: [
    { x: 500, y: 622, anchor: 'middle', text: 'Every Swift file has a C# twin at the same path, with the same names. Change one, change all.' },
  ],
};
