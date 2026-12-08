// Runs an Apps question's node:test files in this process and writes one report.
//
//     node --test-reporter=<file URL of node_reporter.mjs> --test-reporter-destination=stdout node_runner.mjs REPORT TEST...
//
// The working directory is the project (this file and the reporter are copied into its .opengrind folder), with the stack's node_modules reachable from it. Each TEST is a test file, loaded here
// with import(), so its tests run in this process: `node --test` starts a process per file, and the run's sandbox starts none.
// node_reporter.mjs collects each test's outcome; this file writes the report when the process ends. Its shape is the app's
// AppReport (compiled, compileErrors, tests). What a test prints or logs is kept with it (its `output`) and still goes to this
// process's own output, which is the run's whole output.
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { AsyncLocalStorage } from 'node:async_hooks';
import { createRequire, syncBuiltinESMExports } from 'node:module';

const [report, ...files] = process.argv.slice(2);
const og = (globalThis.__openGrindApps ??= { tests: [], loadErrors: [], project: process.cwd() });

/** The innermost place in the project an error's stack names: [file, line], or []. */
export function where(stack, project) {
  for (const line of String(stack ?? '').split('\n')) {
    const found = /\(?((?:file:\/\/)?[^()\s]+):(\d+):\d+\)?\s*$/.exec(line.trim());
    if (!found) continue;
    let file = found[1].startsWith('file://') ? new URL(found[1]).pathname : found[1];
    if (process.platform === 'win32' && /^\/[A-Za-z]:/.test(file)) file = file.slice(1);
    if (!path.isAbsolute(file)) continue; // node:internal/…
    const relative = path.relative(project, file);
    const parts = relative.split(path.sep);
    if (relative.startsWith('..') || path.isAbsolute(relative) || parts.includes('node_modules') || parts[0] === '.opengrind') continue;
    return [relative.split(path.sep).join('/'), Number(found[2])];
  }
  return [];
}
og.where = where;

// Each test's output: stdout and stderr go through as they are and are kept for the test whose code wrote them. Each test's
// function runs inside a store naming the test (node:test's test and it, wrapped before any test file loads), so tests that run
// at once, and a test's late callbacks, keep their own output; a write from outside every test is the run's alone.
const OUTPUT_LIMIT = 64 * 1024; // the most of one test's output kept here; the app cuts it shorter
const outputs = new Map(); // a test's name with its suites ("books > adds a book") → what it printed
const running = new AsyncLocalStorage();
for (const stream of [process.stdout, process.stderr]) {
  const write = stream.write.bind(stream);
  stream.write = (chunk, ...rest) => {
    const name = running.getStore();
    if (name !== undefined) {
      const kept = outputs.get(name) ?? '';
      if (kept.length < OUTPUT_LIMIT) {
        const text = typeof chunk === 'string' ? chunk : Buffer.from(chunk).toString('utf8');
        outputs.set(name, kept + text.slice(0, OUTPUT_LIMIT - kept.length));
      }
    }
    return write(chunk, ...rest);
  };
}
// A test's function, run inside its store: its name with its suites (fullName, Node 22.3 and later). Its arity is kept, since
// node:test reads a second parameter as a done callback.
const inStore = (fn) => {
  if (typeof fn !== 'function') return fn;
  const run = (t, args, self) => (t?.fullName ? running.run(t.fullName, () => fn.apply(self, args)) : fn.apply(self, args));
  return fn.length >= 2 ? function (t, done) { return run(t, [t, done], this); } : function (t) { return run(t, [...arguments], this); };
};
const wrapped = (define) => {
  const each = function (...args) {
    const at = args.findLastIndex((a) => typeof a === 'function');
    if (at >= 0) args[at] = inStore(args[at]);
    return define.apply(this, args);
  };
  for (const kind of ['only', 'skip', 'todo']) if (typeof define[kind] === 'function') each[kind] = wrapped(define[kind]);
  return each;
};
const nodeTest = createRequire(import.meta.url)('node:test');
for (const name of ['test', 'it']) if (typeof nodeTest[name] === 'function') nodeTest[name] = wrapped(nodeTest[name]);
syncBuiltinESMExports();

process.on('exit', () => {
  const compiled = og.loadErrors.length === 0;
  for (const test of og.tests) {
    const output = outputs.get(test.id);
    if (output) test.output = output;
  }
  writeFileSync(report, JSON.stringify({ compiled, compileErrors: og.loadErrors, tests: og.tests }));
});

for (const file of files) {
  try {
    await import(pathToFileURL(path.resolve(file)).href);
  } catch (error) {
    // A syntax error's place is the first line of its stack ("file:line"); another error's is its innermost project frame.
    const syntax = error instanceof SyntaxError ? /^(.*):(\d+)\n/.exec(String(error.stack ?? '')) : null;
    const syntaxFile = syntax && path.isAbsolute(syntax[1]) ? path.relative(og.project, syntax[1]).split(path.sep).join('/') : undefined;
    const [at, line] = syntaxFile && !syntaxFile.startsWith('..') ? [syntaxFile, Number(syntax[2])] : where(error?.stack, og.project);
    og.loadErrors.push({
      file: at ?? file,
      line: line ?? 0,
      message: `${error?.name ?? 'Error'}: ${error?.message ?? String(error)}`.slice(0, 4000),
    });
  }
}
