class Solution {
    public int[] loudAndRich(int[][] richer, int[] quiet) {
        int n = quiet.length;
        List<List<Integer>> below = new ArrayList<>();
        for (int i = 0; i < n; i++) below.add(new ArrayList<>());
        int[] waiting = new int[n];
        for (int[] pair : richer) {
            below.get(pair[0]).add(pair[1]);
            waiting[pair[1]]++;
        }
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) answer[i] = i; // the quietest person found so far
        // A person is ready once every richer person above them has been processed.
        int[] ready = new int[n];
        int tail = 0;
        for (int i = 0; i < n; i++) {
            if (waiting[i] == 0) ready[tail++] = i;
        }
        for (int head = 0; head < tail; head++) {
            int a = ready[head];
            int name = answer[a]; // final, since everyone above a has been processed
            for (int b : below.get(a)) {
                int held = answer[b];
                if (quiet[name] < quiet[held]) answer[b] = name;
                if (--waiting[b] == 0) ready[tail++] = b;
            }
        }
        return answer;
    }
}
