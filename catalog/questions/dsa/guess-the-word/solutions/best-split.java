class Solution {
    public void findSecretWord(String[] words, Master master) {
        List<String> candidates = new ArrayList<>(Arrays.asList(words));
        while (!candidates.isEmpty()) {
            String best = null;
            int bestWorst = Integer.MAX_VALUE;
            for (String g : candidates) {
                int[] buckets = new int[7];
                for (String w : candidates) buckets[overlap(g, w)]++;
                int worst = 0;
                for (int b : buckets) worst = Math.max(worst, b);
                if (worst < bestWorst) {
                    bestWorst = worst;
                    best = g;
                }
            }
            int reply = master.guess(best);
            if (reply == 6) return;
            List<String> next = new ArrayList<>();
            for (String w : candidates)
                if (overlap(best, w) == reply) next.add(w);
            candidates = next;
        }
    }

    private static int overlap(String a, String b) {
        int same = 0;
        for (int i = 0; i < a.length(); i++)
            if (a.charAt(i) == b.charAt(i)) same++;
        return same;
    }
}
