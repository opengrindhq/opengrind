class Solution {
    private String moves;
    private String[] taken;  // the direction of each step on the walk being tried

    public int furthestDistanceFromOrigin(String moves) {
        this.moves = moves;
        taken = new String[moves.length()];
        java.util.Arrays.fill(taken, "");
        return walk(0, 0);
    }

    private int walk(int step, int position) {
        if (step == moves.length()) {
            int distance = Math.abs(position);
            return distance;
        }
        String choices = moves.charAt(step) == '_' ? "LR" : moves.substring(step, step + 1);
        int best = 0;
        for (char choice : choices.toCharArray()) {
            taken[step] = String.valueOf(choice);
            int shift = choice == 'R' ? 1 : -1;
            best = Math.max(best, walk(step + 1, position + shift));
        }
        taken[step] = "";
        return best;
    }
}
