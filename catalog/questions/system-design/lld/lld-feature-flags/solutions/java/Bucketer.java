/** Turns a flag and a user into a fixed bucket from 0 to 99. */
class Bucketer {
    private static final long MOD = 1_000_000_007L;

    static int bucket(String flag, String user) {
        long h = 0;
        for (char c : (flag + "/" + user).toCharArray()) {
            h = (h * 131 + c) % MOD;
        }
        return (int) (h % 100);
    }
}
