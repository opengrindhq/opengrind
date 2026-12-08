class Solution {
    public int[] smallestSufficientTeam(String[] reqSkills, List<List<String>> people) {
        Map<String, Integer> bit = new HashMap<>();
        for (int i = 0; i < reqSkills.length; i++) {
            bit.put(reqSkills[i], 1 << i);
        }
        int full = (1 << reqSkills.length) - 1;
        // team.get(mask): the smallest team found so far that knows exactly the skills in mask.
        List<List<Integer>> team = new ArrayList<>();
        for (int m = 0; m <= full; m++) {
            team.add(null);
        }
        team.set(0, new ArrayList<>());
        for (int p = 0; p < people.size(); p++) {
            int have = 0;
            for (String s : people.get(p)) {
                have |= bit.get(s);
            }
            if (have == 0) {
                continue;
            }
            for (int mask = 0; mask <= full; mask++) {
                List<Integer> cur = team.get(mask);
                if (cur == null) {
                    continue;
                }
                int nxt = mask | have;
                List<Integer> best = team.get(nxt);
                if (best == null || best.size() > cur.size() + 1) {
                    List<Integer> grown = new ArrayList<>(cur);
                    grown.add(p);
                    team.set(nxt, grown);
                }
            }
        }
        List<Integer> answer = team.get(full);
        int[] out = new int[answer.size()];
        for (int i = 0; i < out.length; i++) {
            out[i] = answer.get(i);
        }
        return out;
    }
}
