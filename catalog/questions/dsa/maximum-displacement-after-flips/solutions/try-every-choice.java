class Solution {
    private String commands;
    private StringBuilder taken;
    private int best;

    public int maxDisplacement(String commands, int flips) {
        this.commands = commands;
        taken = new StringBuilder();
        best = 0;
        walk(0, 0, flips);
        return best;
    }

    private void walk(int i, int position, int flipsLeft) {
        int n = commands.length();
        if (i == n) {
            int distance = Math.abs(position);
            best = Math.max(best, distance);
            return;
        }
        int after = n - i - 1;
        for (String choice : new String[] {"flip", "keep"}) {
            int owed = choice.equals("flip") ? flipsLeft - 1 : flipsLeft;
            if (owed < 0 || owed > after) continue;
            boolean forward = (commands.charAt(i) == 'S') == choice.equals("keep");
            taken.append(forward ? 'S' : 'R');
            walk(i + 1, position + (forward ? 1 : -1), owed);
            taken.deleteCharAt(taken.length() - 1);
        }
    }
}
