// Windows only: node.exe's main thread has the 8 MB stack its file names, and Windows can't give a program a bigger
// one when it starts, as the Mac's `ulimit -s` does. So the harness runs on a worker thread instead, with the stack and heap the
// Mac's main thread gets: node node-stack.js <stack MB> <heap MB> <script> <script's arguments...>
'use strict';
const { Worker } = require('node:worker_threads');

const [stackMb, heapMb, script, ...args] = process.argv.slice(2);
const worker = new Worker(script, {
    argv: args,
    resourceLimits: { stackSizeMb: Number(stackMb), maxOldGenerationSizeMb: Number(heapMb) },
});
worker.on('error', (error) => {
    // On the main thread V8 would print this and abort; a worker's heap running out is an error event instead.
    if (error && error.code === 'ERR_WORKER_OUT_OF_MEMORY') {
        process.stderr.write('FATAL ERROR: Reached heap limit Allocation failed - JavaScript heap out of memory\n');
        process.exit(134);
    }
    process.stderr.write(String((error && error.stack) || error) + '\n');
    process.exit(1);
});
worker.on('exit', (code) => process.exit(code));
