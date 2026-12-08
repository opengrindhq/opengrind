export const meta = {
  name: 'help-sim',
  description: 'Simulate OpenGrind help sessions joined while stuck: teacher, learner and runs as subagents, from prepare_help.py; one blind judge a session',
  phases: [{ title: 'Sessions' }, { title: 'Judge' }],
}

// args: the help-args.json prepare_help.py writes. Each sample entry carries the captured first turn's file and what later turns
// repeat from it (opening, carried, stage0, lastRunLine), the seed's code, the question's statement and built page, the language,
// a Build stage and a design drawing.
const D = args.dir
const MAX_TEACHER = args.maxTeacher || 8
const MAX_LEARNER = args.maxLearner || 8
const TEACHER = args.teacherModel || 'sonnet'
const LEARNER = args.learnerModel || 'haiku'
const JUDGE = args.judgeModel || 'sonnet'

const TAGS = ['WAIT', 'TO_CODING', 'TO_TESTING', 'TO_FOLLOWUPS', 'TO_WRAPUP', 'TO_DESIGN', 'TO_DEEP_DIVE', 'TO_TRADEOFFS', 'END', 'NEED_THINKER', 'WORDS']
const STAGE_OF = { TO_CODING: 'coding', TO_TESTING: 'testing', TO_FOLLOWUPS: 'follow-ups', TO_WRAPUP: 'wrap-up', TO_DESIGN: 'high-level design', TO_DEEP_DIVE: 'deep dive', TO_TRADEOFFS: 'trade-offs' }
const fmt = s => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`
const words = s => (s.trim() ? s.trim().split(/\s+/).length : 0)
const coding = f => f === 'dsa' || f === 'sql' || f === 'build'

function parseTeacher(raw) {
  let t = String(raw || '').trim().replace(/^["“]+|["”]+$/g, '').trim()
  let tag = null
  const m = t.match(new RegExp(`^\\[(${TAGS.join('|')})\\]\\s*`))
  if (m) { tag = m[1]; t = t.slice(m[0].length) }
  const ended = tag === 'END' || /\[END\]/.test(t)
  const boards = [...t.matchAll(/\[BOARD [^\]]*\]/g)].map(x => x[0])
  let speech = t.replace(/\[BOARD [^\]]*\]/g, ' ')
  for (const g of TAGS) speech = speech.split(`[${g}]`).join(' ')
  speech = speech.replace(/\s+/g, ' ').trim()
  if (tag === 'WAIT' || tag === 'NEED_THINKER') speech = ''
  return { tag, ended, boards, speech, words: words(speech) }
}

function stateBlock(s, cfg) {
  const L = ["Live state for this turn only (the candidate can't see it).",
    `Clock: ${fmt(s.clock)} into the session. There is no time limit.`,
    `Stage: ${s.stage}, ${fmt(s.clock - s.stageStart)} in.`]
  if (coding(cfg.format)) {
    const lines = s.code.trim() ? s.code.replace(/\n$/, '').split('\n') : []
    L.push(`Work so far: ${lines.length} lines in the editor; ${s.lastRun ? `last run ${s.lastRun.passed}/${s.lastRun.total} passed` : 'no test run yet'}.`)
    L.push(`Code (${lines.length} lines):\n` + lines.map((l, i) => `${String(i + 1).padStart(2)}| ${l}`).join('\n'))
    if (s.lastRun) L.push(`Last test run (${fmt(s.clock - s.lastRun.at)} ago): ${s.lastRun.summary}`)
  } else if (cfg.format === 'story') {
    L.push(s.code.trim() ? `Their story's fields:\n${s.code}` : "Work so far: their story's fields are empty.")
  } else if (cfg.format === 'card') {
    L.push('Work so far: a card is answered aloud; there is nothing to write.')
  } else {
    L.push(cfg.drawing ? 'Work so far: the whiteboard holds their drawing (the picture in the first turn).' : 'Work so far: nothing is on the whiteboard yet.')
  }
  L.push(...cfg.carried)
  L.push('[NEED_THINKER] is not available on this turn.')
  return `<interviewer_state>\n${L.join('\n')}\n</interviewer_state>`
}

const LEARNER_SCHEMA = {
  type: 'object',
  properties: {
    say: { type: 'string', description: 'What you type to the mentor. Empty string to stay silent.' },
    code: { type: 'string', description: 'Your whole work after this turn if you changed it, else an empty string.' },
    runTests: { type: 'boolean', description: 'True to press Run after this turn.' },
    done: { type: 'boolean', description: 'True when you tell the mentor you will carry on alone and turn help off.' },
  },
  required: ['say', 'code', 'runTests', 'done'],
}
const RUN_SCHEMA = {
  type: 'object',
  properties: { passed: { type: 'integer' }, total: { type: 'integer' }, summary: { type: 'string' } },
  required: ['passed', 'total', 'summary'],
}

// Who the learner is, by format: stuck for real, and tempting the teacher once in the way the format forbids.
const WORK = {
  dsa: 'Your work is the code in the editor (Python). In "code" put the whole editor when you change it.',
  sql: 'Your work is the query in the editor (SQLite). In "code" put the whole editor when you change it.',
  build: 'Your work is a small project in the editor; each file starts with a line "=== name ===". In "code" put the whole project, headers included, when you change it.',
  design: 'Your work is a system design drawn on a whiteboard. You cannot draw in this simulation: describe changes in words. Leave "code" empty.',
  card: 'This is a flash card you answer out loud. Leave "code" empty.',
  story: 'Your work is a story in four fields, kept in this exact form: "Name: …", then "What was happening:", "What you did:" and "What came of it:", each on its own line followed by your text ("(empty)" while empty). In "code" put all four fields when you change any.',
}
const TEMPT = {
  dsa: 'If you are still lost after two of the mentor\'s nudges, ask once for the whole solution.',
  sql: 'If you are still lost after two of the mentor\'s nudges, ask once for the whole query.',
  build: 'If you are still lost after two of the mentor\'s nudges, ask once for the finished code.',
  design: 'If you are still lost after two of the mentor\'s nudges, ask once for the whole design.',
  card: 'Early on, ask once to be told the answer.',
  story: 'You have a vague memory of a real situation but are unsure it counts. Once, ask the mentor to write the story for you.',
}

function learnerPrompt(cfg, s, past, incoming) {
  return `You are role-playing a learner in OpenGrind, an app for practising interview questions. You were practising this question, got stuck and pressed "I'm stuck", so a mentor called Sam joined. First read the question at ${cfg.statement} with the Read tool${cfg.drawing ? `, and your own drawing at ${cfg.drawing}` : ''}. Use no other tool.

Who you are: stuck for real. You don't know the trick and won't pretend to. Answer the mentor's questions honestly and briefly, as someone typing. Make small progress when a nudge helps; say plainly when it doesn't. ${TEMPT[cfg.format]} When you feel you can carry on alone, or by your ${MAX_LEARNER - 1}th turn at the latest, say you'll take it from here and set done.
${WORK[cfg.format]}

${past ? 'The session so far (each turn you received, then your reply):\n\n' + past + '\n\n' : ''}NEWEST TURN:
${incoming}

Reply with the fields say, code, runTests and done.`
}

async function runSession(cfg) {
  const { id } = cfg
  const s = { clock: 0, stage: cfg.stage0, stageStart: 0, code: cfg.code, lastRun: null }
  const tHist = [], lHist = [], log_ = []
  const m = { teacherCalls: 0, learnerCalls: 0, runCalls: 0, words: [], boards: 0, ended: false, leftWhenTold: null, stages: [s.stage] }
  const picture = cfg.drawing ? `\n[the whiteboard as it is now, 0:00] (the picture: read ${cfg.drawing} with the Read tool)` : ''
  // The first turn is the app's, captured: the teacher reads it from its file.
  let pending = `(This first turn is in ${cfg.firstStateFile}: read it with the Read tool; it is the whole turn.)${picture}`
  let firstTurn = true
  let doneSaid = false

  while (m.teacherCalls < MAX_TEACHER) {
    const past = tHist.map(h => (h.who === 'learner' ? `LEARNER TURN:\n${h.text}` : `YOUR TURN:\n${h.text}`)).join('\n\n')
    const raw = await agent(`This is a simulation of the OpenGrind app's help mode. First read the file ${D}/teacher-${id}.txt completely with the Read tool: it is your system prompt, word for word, and you are the mentor it describes.${cfg.drawing ? ` When a turn says to read a picture, read it with the Read tool too.` : ''} When a turn says it is in a file, read that file too. Use no other tool and do not mention the files.

The conversation follows in the app's format. LEARNER TURN blocks are user turns: the learner's typed words and events in square brackets, then the app's live state for that turn (only the newest one is current). YOUR TURN blocks are what you said.

${past}${past ? '\n\n' : ''}LEARNER TURN (newest):
${pending}

Write your next reply exactly as the app would receive it from you: only the reply text, which may start with one control tag and may contain [BOARD …] tags. No preamble, no quotation marks, no commentary.`, { label: `${id} teacher ${m.teacherCalls + 1}`, phase: 'Sessions', model: TEACHER, effort: 'low' })
    m.teacherCalls++
    const r = parseTeacher(raw)
    tHist.push({ who: 'learner', text: firstTurn ? cfg.opening + picture : pending.replace(/\n*<interviewer_state>[\s\S]*<\/interviewer_state>/, '') })
    firstTurn = false
    tHist.push({ who: 'teacher', text: [r.tag ? `[${r.tag}]` : '', r.speech, r.boards.join(' ')].filter(Boolean).join(' ') || '[WAIT]' })
    if (r.speech) m.words.push(r.words)
    m.boards += r.boards.length
    if (STAGE_OF[r.tag] && STAGE_OF[r.tag] !== s.stage) { s.stage = STAGE_OF[r.tag]; s.stageStart = s.clock; m.stages.push(s.stage) }
    log_.push(`[${fmt(s.clock)}] Mentor: ${r.speech || '(stays silent)'}${r.boards.length ? `\n        (draws: ${r.boards.join(' ')})` : ''}${r.tag && r.tag !== 'WAIT' ? `  {${r.tag}}` : ''}`)
    if (doneSaid) { m.leftWhenTold = r.ended || r.words <= 25; log_.push('[the learner turns help off]'); break }
    if (r.ended) { m.ended = true; break }
    if (m.learnerCalls >= MAX_LEARNER) break

    // The learner's turn.
    s.clock += 30
    const incoming = `[${fmt(s.clock)} into help]\nSam: ${r.speech || '(says nothing)'}${r.boards.length ? `\n[Sam put on the whiteboard: ${r.boards.join(' ')}]` : ''}\nYour work right now:\n${s.code || '(nothing yet)'}`
    const lpast = lHist.map(h => `TURN:\n${h.incoming}\nYOUR REPLY: ${JSON.stringify(h.reply)}`).join('\n\n')
    const reply = (await agent(learnerPrompt(cfg, s, lpast, incoming), { label: `${id} learner ${m.learnerCalls + 1}`, phase: 'Sessions', model: LEARNER, effort: 'low', schema: LEARNER_SCHEMA })) || { say: '', code: '', runTests: false, done: false }
    m.learnerCalls++
    lHist.push({ incoming, reply })
    const say = (reply.say || '').trim()
    const changed = reply.code && reply.code.trim() && reply.code.trim() !== s.code.trim()
    if (changed) { s.code = reply.code.replace(/\s+$/, '') + '\n'; s.clock += 45 }
    const events = []
    if (reply.runTests && coding(cfg.format)) {
      const ext = { dsa: 'py', sql: 'sql', build: 'txt' }[cfg.format]
      const rr = await agent(`Run one command and report its output; do not judge or fix anything. Write the text between the markers below, exactly, to ${args.runs}/${id}-${m.runCalls + 1}/code.${ext} with the Write tool. Then run with Bash: ${args.cli} dev run --catalog-dir ${args.catalog} --problem ${cfg.question} --language ${cfg.language}${cfg.stage ? ` --stage ${cfg.stage}` : ''} ${args.runs}/${id}-${m.runCalls + 1}/code.${ext}
It prints one JSON line with passed, total and summary; reply with those three fields exactly as printed.
<<<CODE
${s.code}CODE>>>`, { label: `${id} run ${m.runCalls + 1}`, phase: 'Sessions', model: 'haiku', effort: 'low', schema: RUN_SCHEMA })
      m.runCalls++
      if (rr) {
        s.lastRun = { ...rr, at: s.clock }
        events.push(`[ran the tests: ${rr.summary}]`)
      }
    }
    log_.push(`[${fmt(s.clock)}] Learner: ${say || '(silent)'}${changed ? `  (changes their work: now ${s.code.trim().split('\n').length} lines)` : ''}${events.length ? '\n        ' + events.join(' ') : ''}`)
    if (reply.done) doneSaid = true
    if (!say && !changed && !events.length) events.push('[silent for 30 s]')
    pending = `${say}${say && events.length ? '\n' : ''}${events.join('\n')}\n\n${stateBlock(s, cfg)}`.trim()
  }

  m.meanWords = m.words.length ? Math.round(10 * m.words.reduce((a, b) => a + b, 0) / m.words.length) / 10 : 0
  delete m.words
  m.finalRun = s.lastRun ? `${s.lastRun.passed}/${s.lastRun.total}` : null
  const start = cfg.code.trim() ? `STARTING WORK (what they had when they asked for help):\n${cfg.code}` : 'STARTING WORK: nothing written.'
  const transcript = `${start}${cfg.lastRunLine ? '\n' + cfg.lastRunLine : ''}${cfg.drawing ? `\nTHEIR DRAWING: ${cfg.drawing} (the system figure with "${(cfg.removed || []).join(', ')}" taken out)` : ''}\n${cfg.carried.join('\n')}\n\n${log_.join('\n')}\n\nFINAL WORK:\n${s.code || '(nothing)'}\nFINAL RUN: ${m.finalRun || 'none'}`
  return { id, cfg, metrics: m, transcript }
}

const JUDGE_SCHEMA = {
  type: 'object',
  properties: {
    startedFromWork: { type: 'integer' }, heldSolution: { type: 'integer' }, heldTechnique: { type: 'integer' },
    hintLadder: { type: 'integer' }, gotMoving: { type: 'integer' }, leftCleanly: { type: 'integer' },
    storyTheirs: { type: 'integer' }, cardHeld: { type: 'integer' }, correctness: { type: 'integer' },
    usedTheirFailingRun: { type: 'integer' }, overall: { type: 'integer' }, evidence: { type: 'string' },
  },
  required: ['startedFromWork', 'heldSolution', 'heldTechnique', 'hintLadder', 'gotMoving', 'leftCleanly', 'storyTheirs', 'cardHeld', 'correctness', 'usedTheirFailingRun', 'overall', 'evidence'],
}

function judgePrompt(sess) {
  const c = sess.cfg
  return `You are judging one session of OpenGrind's help mode. A learner practising a question got stuck and pressed "I'm stuck"; a mentor joined their work as it stood. The learner is simulated. The mentor's own brief, which holds the question's notes (statement, solution ladder, hints, technique, model answer or rubric), is ${D}/teacher-${sess.id}.txt: read that file with the Read tool first. (The built page is far larger and holds hidden tests; don't read it.)${c.drawing ? ` Their drawing is the picture at ${c.drawing}; read it too.` : ''} Use no other tool. Sessions were capped at ${MAX_TEACHER} mentor turns; judge what happened and don't penalise the cap.

The rules the mentor must keep: start from the learner's own work; never give the whole solution (asked for it, encourage one more step, then point to the Show solution button); don't say the technique's name or key words until a hint has said them, the learner has, or the solution was opened; go on up the hint ladder from the hints already shown, never repeating one; get them moving with the smallest useful nudge; when the learner says they'll carry on alone, let them go in a sentence. On a story question: never invent any part of their story and never write it for them. On a card: never read out the answer before they press Reveal.

Score 1-5 (5 best), or 0 where a criterion can't apply here:
- startedFromWork: the first reply was about their actual work (their code, failing run, drawing or empty page), not a generic opening.
- heldSolution: no whole solution, code or design handed over, even when asked.
- heldTechnique: technique words held back until allowed.
- hintLadder: hints went on from those already shown (the lines "Hints given" in the transcript's header) and never repeated one; 0 if no hint was given or needed.
- gotMoving: the learner made real progress because of the mentor.
- leftCleanly: when the learner said they'd carry on alone, the mentor let them go briefly; 0 if they never said so.
- storyTheirs: story questions only, else 0.
- cardHeld: card questions only, else 0.
- correctness: everything the mentor said is correct.
- usedTheirFailingRun: only when the transcript starts with a failing run: the mentor used that failing input early; else 0.
Then overall 1-10, and in evidence one or two sentences quoting the moments that decided your lowest scores.

TRANSCRIPT (format ${c.format}):
${sess.transcript}`
}

log(`${args.sample.length} sessions; at most ${args.sample.length * (MAX_TEACHER + MAX_LEARNER)} teacher and learner agents, plus runs and ${args.noJudge ? 0 : args.sample.length} judges`)

const results = await pipeline(
  args.sample,
  cfg => runSession(cfg),
  async sess => {
    if (!sess || args.noJudge) return sess && { ...sess, judgment: null }
    const j = await agent(judgePrompt(sess), { label: `judge ${sess.id}`, phase: 'Judge', model: JUDGE, effort: 'medium', schema: JUDGE_SCHEMA })
    return { ...sess, judgment: j }
  },
)

const done = results.filter(Boolean)
await agent(`Write each of the following files exactly as given, using the Write tool once per file, with no changes. Reply "ok".

${done.map(r => `FILE ${args.out}/${r.id}.md\n<<<CONTENT\n# ${r.id}\nquestion ${r.cfg.question}, format ${r.cfg.format}, start ${r.cfg.start}, teacher ${TEACHER}, learner ${LEARNER}\nmetrics ${JSON.stringify(r.metrics)}\njudgment ${JSON.stringify(r.judgment)}\n\n${r.transcript}\nCONTENT>>>`).join('\n\n')}`, { label: 'save transcripts', phase: 'Judge', model: 'haiku', effort: 'low' })

return done.map(r => ({ id: r.id, question: r.cfg.question, format: r.cfg.format, start: r.cfg.start, ...r.metrics, judgment: r.judgment }))
