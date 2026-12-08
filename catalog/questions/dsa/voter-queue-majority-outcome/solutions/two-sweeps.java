class Solution {
    public String electionOutcome(String queue) {
        int n = queue.length();
        int far = 2 * n + 5;
        int[] distB = new int[n];
        int[] distA = new int[n];
        Arrays.fill(distB, far);
        Arrays.fill(distA, far);
        int lastB = -1;
        for (int i = 0; i < n; i++) {
            if (queue.charAt(i) == 'B') lastB = i;
            if (lastB >= 0) distB[i] = i - lastB;
        }
        int nextA = -1;
        for (int i = n - 1; i >= 0; i--) {
            if (queue.charAt(i) == 'A') nextA = i;
            if (nextA >= 0) distA[i] = nextA - i;
        }
        int a = 0, b = 0;
        for (int i = 0; i < n; i++) {
            char c = queue.charAt(i);
            if (c == 'A') a++;
            else if (c == 'B') b++;
            else if (distA[i] < distB[i]) a++;
            else if (distB[i] < distA[i]) b++;
        }
        if (a > b) return "A";
        if (b > a) return "B";
        return "TIE";
    }
}
