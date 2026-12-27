class Solution {
    public int[] loudAndRich(int[][] richer, int[] quiet) {
        int n = quiet.length;
        List<List<Integer>> above = new ArrayList<>();
        for (int i = 0; i < n; i++) above.add(new ArrayList<>());
        for (int[] pair : richer) above.get(pair[1]).add(pair[0]);
        int[] answer = new int[n];
        for (int x = 0; x < n; x++) {
            boolean[] found = new boolean[n];
            found[x] = true;
            List<Integer> group = new ArrayList<>(); // everyone guaranteed at least as rich as x
            group.add(x);
            int best = x;
            for (int i = 0; i < group.size(); i++) { // the group grows while we read it
                int person = group.get(i);
                if (quiet[person] < quiet[best]) best = person;
                for (int a : above.get(person)) {
                    if (!found[a]) {
                        found[a] = true;
                        group.add(a);
                    }
                }
            }
            answer[x] = best;
        }
        return answer;
    }
}
