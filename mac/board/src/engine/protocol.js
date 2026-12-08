// window.opengrind.board.call: requests in, responses out (package P6; plan section 3.4).
//
// One entry point beside the page's older API, never replacing it. Calls run one at a time in the
// order they came, so a cue sent while `open` waits for its fonts is applied after the open. A host
// that can't await a promise sets post: true and gets the response posted as well, as
// {type: "board", ...response}. Pure: the page's own work (the fonts, taking old ink away) comes in
// as the `prepare` and `reset` hooks.

import { client } from "./formats.js";

const OPS = new Set(["open", "cue", "report", "reply", "close", "trace", "args", "trial", "figure"]);
const ID = /^[a-z][a-z0-9]*(?:-[a-z0-9]+)*$/;

/**
 * A run's shape (board.schema.json run), as far as the page reads it. A stored run has its walk; a run the trace call brings
 * may leave it out, and the page gives it one (figure.json engine.trace).
 */
function checkRun(run, what, { walk = true } = {}) {
  if (!isObject(run)) throw bad(`${what} is not a run`);
  for (const field of ["solution", "test"]) if (typeof run[field] !== "string") throw bad(`${what} needs ${field}, a text`);
  if (!isObject(run.args)) throw bad(`${what} needs args, the test's arguments by name`);
  if (!Object.hasOwn(run, "expected")) throw bad(`${what} needs expected, the test's answer`);
  if ((walk || run.walk !== undefined) && (!isObject(run.walk) || !["loop", "call"].includes(run.walk.steps))) throw bad(`${what} needs walk, with steps loop or call`);
  if (!isObject(run.trace) || !Array.isArray(run.trace.frames)) throw bad(`${what} needs trace, with its frames`);
  if (run.trace.solution !== run.solution || run.trace.test !== run.test) throw bad(`${what}'s trace is of another solution or test`);
}
const ROOMS = new Set(["lesson", "debrief", "interview"]);

const isObject = (value) => value !== null && typeof value === "object" && !Array.isArray(value);

class Refusal extends Error {
  constructor(code, hint) {
    super(hint);
    this.code = code;
  }
}

const bad = (hint) => new Refusal("bad-request", hint);

/** Whether a format number in the request is one this page can read. */
function checkFormat(value, page, what) {
  if (value === undefined) return;
  if (!Number.isInteger(value) || value < 1) throw bad(`${what} must be a whole number of 1 or more`);
  if (value > page) throw new Refusal("newer-format", `${what} ${value} is newer than this page's ${page}`);
}

function checkOpen(request) {
  if (!ROOMS.has(request.room)) throw bad(`room must be one of ${[...ROOMS].join(", ")}`);
  if (!isObject(request.facts)) throw bad("open needs facts");
  if (!Array.isArray(request.figures)) throw bad("open needs figures, a list");
  if (!isObject(request.values)) throw bad("open needs values");
  request.figures.forEach((figure, i) => {
    if (!isObject(figure)) throw bad(`figures[${i}] is not a figure`);
    checkFormat(figure.format, client.figure, `figures[${i}] format`);
  });
  if (request.runs !== undefined) {
    if (!Array.isArray(request.runs)) throw bad("runs must be a list");
    request.runs.forEach((run, i) => checkRun(run, `runs[${i}]`));
  }
}

function checkTag(tag, what) {
  if (!isObject(tag) || typeof tag.text !== "string" || !Array.isArray(tag.cues) || tag.cues.length === 0) throw bad(`${what} must be {text, cues} with one cue or more`);
  tag.cues.forEach((cue, i) => {
    if (!isObject(cue) || typeof cue.verb !== "string" || typeof cue.text !== "string" || !isObject(cue.args)) throw bad(`${what}.cues[${i}] must be {verb, text, args}`);
  });
}

/** A drawer's figure as the host brings it (board.schema.json drawerFigure): the reply itself is the board's to check. */
function checkFigure(request, what) {
  if (!isObject(request)) throw bad(`${what} must be {cue, figure}`);
  if (typeof request.cue !== "string" || !/^draw\s/.test(request.cue)) throw bad(`${what} needs cue, the draw cue's text`);
  if (!("figure" in request)) throw bad(`${what} needs figure, the drawer's reply`);
  if (request.named !== undefined && (typeof request.named !== "string" || !ID.test(request.named) || request.named.length > 32)) throw bad(`${what}'s named must be an id`);
  if (request.said !== undefined && (!isObject(request.said) || !Object.values(request.said).every((v) => typeof v === "number" && Number.isFinite(v)))) throw bad(`${what}'s said must map names to numbers`);
  if (request.trial !== undefined && typeof request.trial !== "boolean") throw bad(`${what}'s trial must be true or false`);
}

function checkCue(request) {
  if (!Number.isInteger(request.seq) || request.seq < 1) throw bad("seq must be a whole number of 1 or more");
  checkTag(request.tag, "tag");
  if (request.heading !== undefined && request.heading !== null && (typeof request.heading !== "string" || request.heading.length > 200)) throw bad("heading must be a text of at most 200 characters, or null");
}

/**
 * @param {{board: object, post?: (message: object) => void, prepare?: () => Promise<void> | void,
 *   reset?: () => void}} parts board is the engine (board.js); post delivers a message to the
 *   host; prepare runs before an open writes anything (the page loads its fonts); reset takes
 *   every bit of engine ink away (on open, from an earlier open, and on close).
 * @returns {{call: (request: object) => Promise<object>}}
 */
export function createProtocol({ board, post, prepare = () => {}, reset = () => {} }) {
  let open = false;
  let queue = Promise.resolve();

  async function handle(request) {
    if (!isObject(request)) throw bad("a request is an object");
    if (request.v === undefined) throw bad("v is missing");
    checkFormat(request.v, 1, "v");
    if (typeof request.id !== "string") throw bad("id must be a string");
    if (!OPS.has(request.op)) throw bad(`op must be one of ${[...OPS].join(", ")}`);
    if (request.post !== undefined && typeof request.post !== "boolean") throw bad("post must be true or false");
    switch (request.op) {
      case "open": {
        checkOpen(request);
        await prepare();
        if (open) board.close();
        open = false;
        reset();
        const opened = await board.open({ room: request.room, facts: request.facts, figures: request.figures, values: request.values, runs: request.runs ?? [] });
        open = true;
        return { engine: opened.engine, report: opened.report };
      }
      case "cue": {
        if (!open) throw new Refusal("not-open", "open the board first");
        checkCue(request);
        const applied = await board.apply(request.tag, request.seq, request.heading ?? null);
        return { seq: request.seq, results: applied.results, report: applied.report };
      }
      case "report":
        if (!open) throw new Refusal("not-open", "open the board first");
        return { report: await board.report() };
      case "reply":
        // The host heard the teacher's reply numbered reply: marks age (figure.json marks.ageing).
        if (!open) throw new Refusal("not-open", "open the board first");
        if (!Number.isInteger(request.reply) || request.reply < 1) throw bad("reply must be a whole number of 1 or more");
        if (request.aimed !== undefined && (!Array.isArray(request.aimed) || !request.aimed.every((a) => typeof a === "string"))) throw bad("aimed must be a list of addresses");
        {
          const replied = await board.reply(request.reply, request.aimed ?? []);
          return { report: replied.report, effects: replied.effects ?? [] };
        }
      case "trace":
        // A run the app recorded, held from now on beside the stored ones (figure.json engine.trace); or forget, which lets go
        // of every run of yours. The answer to a run is held: what the page now holds, or why it holds nothing.
        if (!open) throw new Refusal("not-open", "open the board first");
        if ((request.run === undefined) === (request.forget === undefined)) throw bad("trace brings a run, or forget");
        if (request.forget !== undefined) {
          if (request.forget !== "yours") throw bad("forget names yours, the learner's runs");
          return board.forget();
        }
        checkRun(request.run, "run", { walk: false });
        return { held: board.trace(request.run) };
      case "args":
        // What a try cue will run, read by the parameters' types, so the app records exactly what the page will show (engine.try).
        if (!open) throw new Refusal("not-open", "open the board first");
        if (typeof request.cue !== "string" || !/^try\s/.test(request.cue)) throw bad("args needs cue, a try cue's text");
        return { args: board.args(request.cue) };
      case "trial":
        // What tags would do before they are spoken (figure.json engine.trial): the board is left as it was.
        if (!open) throw new Refusal("not-open", "open the board first");
        if (!Array.isArray(request.tags)) throw bad("trial needs tags, the tags not drawn yet, in order");
        request.tags.forEach((tag, i) => checkTag(tag, `tags[${i}]`));
        checkTag(request.tag, "tag");
        if (request.seqs !== undefined && !(Array.isArray(request.seqs) && request.seqs.length === request.tags.length && request.seqs.every((n) => Number.isInteger(n) && n >= 0))) {
          throw bad("trial's seqs gives a seq of 0 or more for each of tags");
        }
        if (request.figures !== undefined && !Array.isArray(request.figures)) throw bad("figures must be a list");
        (request.figures ?? []).forEach((f, i) => checkFigure(f, `figures[${i}]`));
        {
          const tried = await board.trial(request.tags, request.tag, request.seqs, request.figures ?? []);
          const through = board.through?.();
          return { tried, ...(Number.isInteger(through) ? { through } : {}) };
        }
      case "figure": {
        // The drawer's reply to a draw cue (figure.json engine.drawer): put up, or with trial only tried.
        if (!open) throw new Refusal("not-open", "open the board first");
        checkFigure(request, "figure");
        const { cue, named, figure, said, trial } = request;
        return board.figure({ cue, named, figure, said, trial });
      }
      default:
        if (open) board.close();
        open = false;
        reset();
        return {};
    }
  }

  async function answer(request) {
    const id = isObject(request) && typeof request.id === "string" ? request.id : "";
    let response;
    try {
      response = { v: 1, id, ok: true, ...(await handle(request)) };
    } catch (error) {
      const code = error instanceof Refusal ? error.code : "bad-request";
      const hint = error instanceof Refusal ? error.message : `the board failed: ${error?.message ?? error}`;
      response = { v: 1, id, ok: false, error: { code, hint } };
    }
    // A trial's answer is never posted: it is no answer of the board's (figure.json engine.trial).
    if (isObject(request) && request.post === true && request.op !== "trial" && !(request.op === "figure" && request.trial === true)) post?.({ type: "board", ...response });
    return response;
  }

  return {
    call(request) {
      const next = queue.then(() => answer(request));
      queue = next.catch(() => {});
      return next;
    },
    /** Whether a session is open. */
    get isOpen() {
      return open;
    },
  };
}
