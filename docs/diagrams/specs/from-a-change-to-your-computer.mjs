// How a change reaches people: the checks, the pull request, then the Publisher or a release.
export default {
  title: 'From a change to people\'s computers',
  size: [1060, 480],
  boxes: [
    { id: 'you', x: 20, y: 45, w: 160, h: 100, tone: 'green', title: 'You', lines: ['or your agent'] },
    { id: 'check', x: 215, y: 45, w: 200, h: 100, tone: 'blue', title: 'local.sh check', lines: ['what CI runs,', 'on your machine'] },
    { id: 'pr', x: 450, y: 45, w: 180, h: 100, tone: 'violet', title: 'Pull request', lines: ['CI, then a', 'maintainer review'] },
    { id: 'main', x: 670, y: 55, w: 150, h: 80, tone: 'grey', shape: 'pill', title: 'main' },
    { id: 'publisher', x: 650, y: 220, w: 190, h: 95, tone: 'blue', title: 'Publisher', lines: ['checks, signs,', 'uploads'] },
    { id: 'files', x: 875, y: 215, w: 180, h: 105, tone: 'orange', shape: 'db', title: 'Files', lines: ['apps fetch only', 'what changed'] },
    { id: 'release', x: 650, y: 360, w: 190, h: 95, tone: 'pink', title: 'Release', lines: ['signed and', 'notarized'] },
    { id: 'updates', x: 860, y: 360, w: 195, h: 95, tone: 'green', title: 'Updates', lineSize: 15, lines: ['Mac & Linux: GitHub', 'Windows: the Store'] },
    { id: 'rules', x: 20, y: 205, w: 330, h: 200, tone: 'yellow', shape: 'note', align: 'left', title: 'Every PR keeps these',
      lines: ['run local.sh check first', 'change all three apps together', 'outputs come from running code', 'no links to other websites'] },
  ],
  arrows: [
    { from: 'you', to: 'check' },
    { from: 'check', to: 'pr' },
    { from: 'pr', to: 'main' },
    { from: 'main', to: 'publisher', fromSide: 'b', toSide: 't', label: 'questions, lists', labelPos: [826, 180] },
    { from: 'main', to: 'release', fromSide: 'b-60', toSide: 'l', via: [[685, 175], [610, 175], [610, 407]],
      label: 'app code, when a\nmaintainer cuts a release', labelPos: [505, 300] },
    { from: 'publisher', to: 'files' },
    { from: 'release', to: 'updates' },
  ],
};
