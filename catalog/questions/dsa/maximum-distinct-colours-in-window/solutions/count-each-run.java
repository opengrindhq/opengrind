class Solution {
    public int maxDistinctColours(int[] colours, int k) {
        int best = 0;
        for (int start = 0; start + k <= colours.length; start++) {
            Set<Integer> seen = new HashSet<>();  // the different colours in this run
            int spare = -1;  // a ball whose colour the run already has
            for (int i = start; i < start + k; i++) {
                if (seen.contains(colours[i])) spare = i;
                else seen.add(colours[i]);
            }
            int reach = seen.size();
            if (spare >= 0) reach++;  // repaint the spare ball in a new colour
            best = Math.max(best, reach);
        }
        return best;
    }
}
