// The test reporter node_runner.mjs runs node:test with: it collects every test's outcome for the report and prints nothing.
import path from 'node:path';

const og = (globalThis.__openGrindApps ??= { tests: [], loadErrors: [], project: process.cwd() });

export default async function* reporter(source) {
  // A test's name with the suites it is in: "appointments > books a free slot".
  const names = [];
  for await (const event of source) {
    if (event.type === 'test:start') {
      names[event.data.nesting] = event.data.name;
      continue;
    }
    if (event.type !== 'test:pass' && event.type !== 'test:fail') continue;
    const data = event.data;
    const details = data.details ?? {};
    const name = [...names.slice(0, data.nesting), data.name].join(' > ');
    if (details.type === 'suite') {
      // A suite fails for its tests, already reported; only a failure of its own (a hook, its body) is reported here.
      const failure = details.error?.failureType;
      if (event.type === 'test:pass' || failure === 'subtestsFailed') continue;
    }
    const record = { id: name, passed: event.type === 'test:pass', ms: Math.round((details.duration_ms ?? 0) * 1000) / 1000 };
    if (data.skip !== undefined || data.todo !== undefined) {
      record.passed = true;
      record.message = `Skipped${typeof data.skip === 'string' ? ': ' + data.skip : ''}`;
    }
    if (event.type === 'test:fail') {
      const error = details.error?.cause ?? details.error;
      record.message = `${error?.name ?? 'Error'}: ${error?.message ?? String(error)}`.slice(0, 4000);
      const [file, line] = og.where?.(error?.stack, og.project) ?? [];
      if (file) {
        record.file = file;
        record.line = line;
      } else if (data.file) {
        record.file = path.relative(og.project, data.file).split(path.sep).join('/');
        record.line = data.line;
      }
    }
    og.tests.push(record);
  }
}
