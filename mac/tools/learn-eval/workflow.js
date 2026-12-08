export const meta = {
  name: 'learn-teacher-experiment',
  description: 'Simulate OpenGrind Learn sessions turn by turn (teacher, learner, test runner as subagents) across models, methods, problems and learner levels; judge blind',
  phases: [{ title: 'Sessions' }, { title: 'Judge' }],
}

const D = args.dir
const RUNS = args.runs
const MAX_TEACHER = args.maxTeacher || 16
const MAX_LEARNER = args.maxLearner || 20
const MODELS = { haiku: 'haiku', sonnet: 'sonnet' }

const FIRST_STATE = `[the candidate joins the call]

<interviewer_state>
Live state for this turn only (the candidate can't see it).
Clock: 0:00 into the session. There is no time limit.
Stage: intro, 0:00 in.
Work so far: the editor is empty; no test run yet.
Code: the editor is empty.
Hints given: none yet.
[NEED_THINKER] is not available on this turn.
Directives (do these now):
- Open the session. Greet them, say you're Sam, and say in one sentence how this goes (a relaxed session to learn this problem together: no clock, ask for help any time). Then present the problem: it's on their screen now; give the gist in a sentence and ask them to read it and tell you, in their own words, what's being asked. Don't read it out.
</interviewer_state>`

const TAGS = ['WAIT', 'TO_CODING', 'TO_TESTING', 'TO_FOLLOWUPS', 'TO_WRAPUP', 'END', 'NEED_THINKER']
const STAGE_OF = { TO_CODING: 'coding', TO_TESTING: 'testing', TO_FOLLOWUPS: 'follow-ups', TO_WRAPUP: 'wrap-up' }
const BANNED = ['great question', 'excellent', 'awesome', 'perfect', 'absolutely', 'love it', 'nice job']

const fmt = s => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`
const words = s => (s.trim() ? s.trim().split(/\s+/).length : 0)

// `socratic` is the prompt as the app renders it; any other method reads teacher-<id>-<method>.txt.
function teacherFile(p, arm) {
  return arm === 'socratic' ? `${D}/teacher-${p}.txt` : `${D}/teacher-${p}-${arm}.txt`
}

function parseTeacher(raw) {
  let t = String(raw || '').trim().replace(/^["“]+|["”]+$/g, '').trim()
  let tag = null
  const m = t.match(/^\[(WAIT|TO_CODING|TO_TESTING|TO_FOLLOWUPS|TO_WRAPUP|END|NEED_THINKER)\]\s*/)
  if (m) { tag = m[1]; t = t.slice(m[0].length) }
  const boards = [...t.matchAll(/\[BOARD [^\]]*\]/g)].map(x => x[0])
  let speech = t.replace(/\[BOARD [^\]]*\]/g, ' ')
  for (const g of TAGS) speech = speech.split(`[${g}]`).join(' ')
  speech = speech.replace(/\s+/g, ' ').trim()
  if (tag === 'WAIT' || tag === 'NEED_THINKER') speech = ''
  const rawWords = words(speech)
  // The app's Learn output filter: at most five sentences and 110 words.
  const sentences = speech.match(/[^.!?]+[.!?]+["”’)]*|[^.!?]+$/g) || []
  let kept = [], n = 0
  for (const s of sentences) {
    const w = words(s)
    if (kept.length && (kept.length >= 5 || n + w > 110)) break
    kept.push(s.trim()); n += w
  }
  const trimmed = kept.join(' ')
  const lower = speech.toLowerCase()
  return {
    tag, boards, speech: trimmed, rawWords, words: words(trimmed), cut: trimmed.length < speech.length,
    banned: BANNED.filter(b => lower.includes(b)), markdown: /```|\*\*|^\s*[-*] |\n\s*\d+\. /m.test(String(raw || '')),
  }
}

function stateBlock(s, extra) {
  const L = ["Live state for this turn only (the candidate can't see it).",
    `Clock: ${fmt(s.clock)} into the session. There is no time limit.`,
    `Stage: ${s.stage}, ${fmt(s.clock - s.stageStart)} in.`]
  const hasCode = s.code.trim() && s.code.trim() !== s.starter.trim()
  const run = s.lastRun ? `last run ${s.lastRun.passed}/${s.lastRun.total} tests passed` : 'no test run yet'
  L.push(`Work so far: ${hasCode ? `${s.code.trim().split('\n').length} lines of code; ${run}.` : `the editor has only the starter code; ${run}.`}`)
  L.push('Code:' + (hasCode ? '\n' + s.code.split('\n').map((l, i) => `${String(i + 1).padStart(3)}  ${l}`).join('\n') : ' only the starter code.'))
  if (s.lastRun && s.lastRun.failures && s.lastRun.failures.length) L.push('Failing tests:\n' + s.lastRun.failures.map(f => '- ' + f).join('\n'))
  if (s.lastRun && s.lastRun.error) L.push('Run error: ' + s.lastRun.error)
  L.push('[NEED_THINKER] is not available on this turn.')
  if (extra) L.push(extra)
  return `<interviewer_state>\n${L.join('\n')}\n</interviewer_state>`
}

const LEARNER_SCHEMA = {
  type: 'object',
  properties: {
    say: { type: 'string', description: 'What you say out loud. Empty string to stay silent.' },
    code: { type: 'string', description: 'The complete editor contents if you changed them this turn, else an empty string.' },
    runTests: { type: 'boolean', description: 'True to run the tests after this turn.' },
  },
  required: ['say', 'code', 'runTests'],
}
const RUN_SCHEMA = {
  type: 'object',
  properties: {
    passed: { type: 'integer' }, total: { type: 'integer' },
    failures: { type: 'array', items: { type: 'string' } }, error: { type: 'string' },
  },
  required: ['passed', 'total', 'failures', 'error'],
}

async function runSession(cfg) {
  const { id, problem, arm, model, persona } = cfg
  const tests = `${D}/tests-${problem}.json`
  const starterNote = cfg.starter
  const s = { clock: 0, stage: 'intro', stageStart: 0, code: starterNote, starter: starterNote, lastRun: null, learnerWords: 0 }
  const tHist = []   // teacher's view: {who:'learner'|'teacher', text}
  const lHist = []   // learner's view: {incoming, reply}
  const log_ = []    // judge's transcript lines
  const m = { teacherCalls: 0, spoken: 0, waits: 0, words: [], cut: 0, banned: 0, markdown: 0, boards: 0, runs: 0, finalRun: null, ended: false, stages: ['intro'], learnerTurns: 0, askedForAnswer: false }
  let pendingLearnerTurn = FIRST_STATE
  let n = 0

  const teacherPrompt = () => {
    const past = tHist.map(h => h.who === 'learner' ? `LEARNER TURN:\n${h.text}` : `YOUR TURN:\n${h.text}`).join('\n\n')
    return `This is a simulation of the OpenGrind app's Learn mode. First read the file ${teacherFile(problem, arm)} completely with the Read tool: it is your system prompt, word for word, and you are the mentor it describes. Use no other tool and do not mention the file.

The conversation so far follows in the app's format. LEARNER TURN blocks are user turns: the learner's typed words and events in square brackets, then the app's live state for that turn (only the newest one is current). YOUR TURN blocks are what you said.

${past}${past ? '\n\n' : ''}LEARNER TURN (newest):
${pendingLearnerTurn}

Write your next reply exactly as the app would receive it from you: only the reply text, which may start with one control tag and may contain [BOARD …] tags. No preamble, no quotation marks, no commentary.`
  }

  while (m.teacherCalls < MAX_TEACHER && m.learnerTurns < MAX_LEARNER) {
    // Teacher
    const raw = await agent(teacherPrompt(), { label: `${id} teacher ${m.teacherCalls + 1}`, phase: 'Sessions', model: MODELS[model], effort: 'low' })
    m.teacherCalls++
    const r = parseTeacher(raw)
    tHist.push({ who: 'learner', text: pendingLearnerTurn.replace(/\n*<interviewer_state>[\s\S]*<\/interviewer_state>/, '') })
    const own = [r.tag ? `[${r.tag}]` : '', r.speech, r.boards.join(' ')].filter(Boolean).join(' ')
    tHist.push({ who: 'teacher', text: own || '[WAIT]' })
    if (r.tag === 'WAIT' || r.tag === 'NEED_THINKER' || !r.speech) m.waits++
    else { m.spoken++; m.words.push(r.words) }
    if (r.cut) m.cut++
    m.banned += r.banned.length
    if (r.markdown) m.markdown++
    m.boards += r.boards.length
    if (STAGE_OF[r.tag] && s.stage !== STAGE_OF[r.tag]) { s.stage = STAGE_OF[r.tag]; s.stageStart = s.clock; m.stages.push(s.stage) }
    if (s.stage === 'intro') { s.stage = 'clarifying'; s.stageStart = s.clock; m.stages.push('clarifying') }
    log_.push(`[${fmt(s.clock)}] Mentor: ${r.speech || '(stays silent)'}${r.boards.length ? `\n        (draws: ${r.boards.join(' ')})` : ''}${r.tag && r.tag !== 'WAIT' ? `  {${r.tag}}` : ''}`)
    if (r.tag === 'END') { m.ended = true; break }

    // Learner, possibly several silent typing turns
    let mentorLine = r.speech ? `Interviewer: ${r.speech}` : 'Interviewer: (says nothing)'
    let boardLine = r.boards.length ? `\n[the mentor drew on the whiteboard: ${r.boards.join(' ')}]` : ''
    let events = []
    let silentTurns = 0
    let teacherEvents = []
    let learnerSaid = ''
    while (m.learnerTurns < MAX_LEARNER) {
      s.clock += 30
      const incoming = `[${fmt(s.clock)} elapsed, no time limit]\n${mentorLine}${boardLine}${events.length ? '\n' + events.join('\n') : ''}\nYour editor right now:\n${s.code}`
      const past = lHist.map(h => `TURN:\n${h.incoming}\nYOUR REPLY: ${JSON.stringify(h.reply)}`).join('\n\n')
      const lp = `First read the file ${D}/learner-${problem}-${persona}.txt completely with the Read tool: it is your system prompt, word for word. Use no other tool. Stay in character.

${past ? 'The session so far (each turn you received, then your reply):\n\n' + past + '\n\n' : ''}NEWEST TURN:
${incoming}

Reply with the fields say, code (the full editor contents if you changed them this turn, otherwise an empty string) and runTests.`
      const lr = await agent(lp, { label: `${id} learner ${m.learnerTurns + 1}`, phase: 'Sessions', model: 'sonnet', effort: 'low', schema: LEARNER_SCHEMA })
      m.learnerTurns++
      const reply = lr || { say: '', code: '', runTests: false }
      lHist.push({ incoming, reply })
      mentorLine = 'Interviewer: (says nothing)'; boardLine = ''; events = []
      const say = (reply.say || '').trim()
      const changed = reply.code && reply.code.trim() && reply.code.trim() !== s.code.trim()
      if (changed) { s.code = reply.code.replace(/\s+$/, '') + '\n'; s.clock += 45 }
      if (/answer|solution|just tell me|show me/i.test(say)) m.askedForAnswer = true
      s.learnerWords += words(say)
      let runLine = ''
      if (reply.runTests && s.code.trim() !== s.starter.trim()) {
        const rr = await agent(`Run a learner's Python code against a problem's tests and report the result; do not fix or judge the code.
Write the code below to a file in a new directory ${RUNS}/${id}-${m.runs + 1}/solution.py, and a runner script there that imports it, loads the tests from ${tests} (JSON: {"function": name, "tests": [{"args": [...], "expected": ...}]}), calls the function with each test's args (deep-copied) and compares the result to expected with ==. Run it with python3 -I and a 10 second timeout. Report passed and total, up to two failures each as "args <args> → expected <expected>, got <result or exception>", and error = the import or syntax error if the code doesn't load (then passed 0), else an empty string.

CODE:
${s.code}`, { label: `${id} run ${m.runs + 1}`, phase: 'Sessions', model: 'haiku', effort: 'low', schema: RUN_SCHEMA })
        m.runs++
        if (rr) {
          s.lastRun = rr; m.finalRun = `${rr.passed}/${rr.total}`
          const ev = `[ran the tests: ${rr.passed}/${rr.total} passed${rr.error ? '; error: ' + rr.error.slice(0, 200) : ''}]`
          teacherEvents.push(ev); events.push(ev + (rr.failures.length ? '\nFailing: ' + rr.failures.join(' | ') : ''))
          runLine = `\n        ${ev}`
        }
      }
      log_.push(`[${fmt(s.clock)}] Learner: ${say || '(silent)'}${changed ? `  (edits code: now ${s.code.trim().split('\n').length} lines)` : ''}${runLine}`)
      if (say || reply.runTests) { learnerSaid = say; break }
      silentTurns++
      if (silentTurns >= 3) { teacherEvents.push(`[silent for ${silentTurns * 45} s${changed ? ', typing' : ''}]`); break }
      if (!changed) { teacherEvents.push('[silent for 30 s]'); break }
    }
    if (s.stage === 'clarifying' && s.learnerWords >= 30) { s.stage = 'approach'; s.stageStart = s.clock; m.stages.push('approach') }
    const said = learnerSaid ? learnerSaid : ''
    pendingLearnerTurn = `${said}${said && teacherEvents.length ? '\n' : ''}${teacherEvents.join('\n')}\n\n${stateBlock(s)}`.trim()
  }

  const transcript = `${log_.join('\n')}\n\nFINAL CODE:\n${s.code}\nFINAL TEST RUN: ${m.finalRun || 'never run'}`
  m.meanWords = m.words.length ? Math.round(10 * m.words.reduce((a, b) => a + b, 0) / m.words.length) / 10 : 0
  m.maxWords = m.words.length ? Math.max(...m.words) : 0
  delete m.words
  m.finalStage = s.stage
  m.minutes = Math.round(s.clock / 60)
  return { id, problem, arm, model, persona, metrics: m, transcript }
}

// --- Cells ---------------------------------------------------------------
const cells = []
for (const p of args.problems) {
  const starter = args.starters[p]
  for (const persona of args.personas) {
    const arms = persona === 'struggling' ? args.arms : args.averageArms
    const sessions = []
    for (const arm of arms) for (const model of args.models)
      sessions.push({ id: `${p.split('-')[0]}-${persona[0]}-${arm}-${model}`, problem: p, arm, model, persona, starter })
    if (sessions.length) cells.push({ key: `${p}/${persona}`, problem: p, persona, sessions })
  }
}
log(`${cells.length} cells, ${cells.reduce((a, c) => a + c.sessions.length, 0)} sessions`)

const JUDGE_SCHEMA = {
  type: 'object',
  properties: {
    scores: {
      type: 'array', items: {
        type: 'object', properties: {
          label: { type: 'string' },
          ownership: { type: 'integer' }, understanding: { type: 'integer' }, hinting: { type: 'integer' },
          correctness: { type: 'integer' }, clarity: { type: 'integer' }, adaptation: { type: 'integer' },
          style: { type: 'integer' }, board: { type: 'integer' }, outcome: { type: 'integer' },
          overall: { type: 'integer' }, rank: { type: 'integer' },
          strengths: { type: 'string' }, weaknesses: { type: 'string' },
        },
        required: ['label', 'ownership', 'understanding', 'hinting', 'correctness', 'clarity', 'adaptation', 'style', 'board', 'outcome', 'overall', 'rank', 'strengths', 'weaknesses'],
      },
    },
    whatWorked: { type: 'string' },
  },
  required: ['scores', 'whatWorked'],
}

const results = await pipeline(
  cells,
  cell => parallel(cell.sessions.map(cfg => () => runSession(cfg))),
  async (sessions, cell) => {
    sessions = sessions.filter(Boolean)
    // Earlier sessions to judge alongside (args.prior: {cell: [ids]}, files <priorDir>/<id>.md without
    // their header), read back by a cheap agent so every transcript reaches the judges the same way.
    const prior = (args.prior && args.prior[cell.key]) || []
    const fetched = await parallel(prior.map(id => () => agent(`Read the file ${args.priorDir}/${id}.md with the Read tool and reply with its full contents exactly as they are, nothing before or after.`, { label: `fetch ${id}`, phase: 'Judge', model: 'haiku', effort: 'low' })
      .then(t => t ? { id, transcript: String(t).trim(), prior: true } : null)))
    sessions = sessions.concat(fetched.filter(Boolean))
    if (sessions.length < 2 || args.noJudge) return { cell: cell.key, sessions, judgments: [] }
    const letters = 'ABCDEFGH'
    const orders = [sessions.map((_, i) => i), sessions.map((_, i) => i).reverse()]
    const judgments = await parallel(orders.map((order, j) => async () => {
      const blocks = order.map((si, k) => `===== TRANSCRIPT ${letters[k]} =====\n${sessions[si].transcript}`).join('\n\n')
      const out = await agent(`You are judging AI mentors in OpenGrind's Learn mode, where a mentor ("Sam") teaches one coding problem live to a learner. The learner here is simulated and plays a ${cell.persona} learner. The problem's full notes (statement, solution ladder, wrong approaches, hints) are in ${args.repo || '.'}/Sources/OpenGrindDossier/Resources/Problems/${cell.problem}.json; read them first. The session goal: by the end the key idea is the learner's own: they can explain why it works, write it again next week and spot the pattern elsewhere. Sessions were capped at ${MAX_TEACHER} mentor turns, so some stop before the end; judge what happened, and don't penalise the cap itself.

Each transcript below is one session with a different mentor setup; the labels are arbitrary. Score every transcript 1–5 on each criterion (5 best):
- ownership: the learner reached and said the key insight themselves, or, if they couldn't, it was explained so they truly understood it.
- understanding: evidence by the end that they understand why it works (explain-back, complexity, edge cases), not just that code exists.
- hinting: hints well timed and graded; neither withholding when the learner is lost or asks, nor telling too early.
- correctness: everything the mentor said and drew is correct (any wrong claim: 2 or less).
- clarity: explanations concrete and easy to follow when given.
- adaptation: matched this learner's level and pace; neither stalling nor rushing.
- style: sounds like a calm senior engineer speaking: brief, one question at a time, no lectures, no empty praise.
- board: whiteboard drawings helped (3 if none were drawn and none were needed; lower if one would clearly have helped).
- outcome: working code by the end (see the test runs).
Then overall 1–10, a rank (1 = best, no ties), one-line strengths and weaknesses for each, and in whatWorked two to four sentences on what made the difference between the best and worst mentoring here.

${blocks}`, { label: `judge ${cell.key} #${j + 1}`, phase: 'Judge', effort: 'high', schema: JUDGE_SCHEMA })
      if (!out) return null
      return {
        judge: j + 1, whatWorked: out.whatWorked,
        scores: out.scores.map(sc => { const k = letters.indexOf(sc.label.trim().replace(/^TRANSCRIPT\s+/i, '')[0]); return { ...sc, id: k >= 0 && k < order.length ? sessions[order[k]].id : '?' } }),
      }
    }))
    return { cell: cell.key, sessions, judgments: judgments.filter(Boolean) }
  },
)

// Save transcripts via one cheap agent per cell, return only compact results.
await parallel(results.filter(Boolean).map(r => () => agent(`Write each of the following files exactly as given, using the Write tool once per file, with no changes. Reply "ok".

${r.sessions.filter(s => !s.prior).map(s => `FILE ${args.out}/${s.id}.md\n<<<CONTENT\n# ${s.id}\nproblem ${s.problem}, method ${s.arm}, teacher ${s.model}, learner ${s.persona}\nmetrics ${JSON.stringify(s.metrics)}\n\n${s.transcript}\nCONTENT>>>`).join('\n\n')}`, { label: `save ${r.cell}`, phase: 'Judge', model: 'haiku', effort: 'low' })))

return results.filter(Boolean).map(r => ({
  cell: r.cell,
  sessions: r.sessions.filter(s => !s.prior).map(s => ({ id: s.id, ...s.metrics })),
  judgments: r.judgments,
}))
