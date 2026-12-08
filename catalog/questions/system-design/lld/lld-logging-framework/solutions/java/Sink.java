/** Where finished lines end up: a console, a file, or memory in the tests. */
interface Sink {
    void write(String line);
}
