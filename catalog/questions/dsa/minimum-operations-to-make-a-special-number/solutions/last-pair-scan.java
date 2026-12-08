class Solution {
    public int minimumOperations(String num) {
        int n = num.length();
        int best = n;  // delete every digit: nothing is left, which reads as 0
        if (num.indexOf('0') >= 0) {
            best = n - 1;  // keep a single 0
        }
        String[] endings = {"00", "25", "50", "75"};
        for (String e : endings) {
            int tail = num.lastIndexOf(e.charAt(1));
            if (tail <= 0) continue;
            int head = num.lastIndexOf(e.charAt(0), tail - 1);
            if (head < 0) continue;
            best = Math.min(best, n - 2 - head);
        }
        return best;
    }
}
