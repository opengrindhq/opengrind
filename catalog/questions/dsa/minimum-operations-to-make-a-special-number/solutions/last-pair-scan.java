class Solution {
    public int minimumOperations(String num) {
        int n = num.length();
        int best = n;  // delete every digit: nothing is left, which reads as 0
        if (num.indexOf('0') >= 0) {
            best = n - 1;  // keep a single 0
        }
        String[] endings = {"00", "25", "50", "75"};
        for (String pair : endings) {
            int tail = num.lastIndexOf(pair.charAt(1));
            if (tail <= 0) continue;
            int head = num.lastIndexOf(pair.charAt(0), tail - 1);
            if (head == -1) continue;
            // Keep everything before head, then the pair itself.
            int cost = n - 2 - head;
            best = Math.min(best, cost);
        }
        return best;
    }
}
