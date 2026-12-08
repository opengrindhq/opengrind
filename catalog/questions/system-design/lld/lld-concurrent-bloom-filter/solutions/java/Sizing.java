/** Sums on whole numbers that say how a filter of some size will behave. */
class Sizing {
    static int falseAlarmPpm(int setBits, int bits, int hashes) {
        long ppm = 1000000;
        for (int i = 0; i < hashes; i++) {
            ppm = ppm * setBits / bits;
        }
        return (int) ppm;
    }

    static int suggestHashes(int bits, int items) {
        if (bits < 1 || items < 1) {
            return 0;
        }
        long k = ((long) bits * 693 + (long) items * 500) / ((long) items * 1000);
        return (int) Math.max(1, Math.min(32, k));
    }
}
