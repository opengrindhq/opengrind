class Solution {
    // The pieces that add up to `day` shares, or an empty list when they can't.
    private List<Integer> handOver(List<Integer> pieces, int day) {
        List<Integer> chosen = new ArrayList<>();
        int left = day;
        for (int i = pieces.size() - 1; i >= 0; i--) {
            int piece = pieces.get(i);
            if (piece <= left) {
                chosen.add(piece);
                left -= piece;
            }
        }
        return left == 0 ? chosen : new ArrayList<>();
    }

    public int minCuts(int days) {
        List<Integer> pieces = new ArrayList<>();
        int used = 0;  // shares of the bar already made into pieces
        int day = 1;
        while (day <= days) {
            List<Integer> held = handOver(pieces, day);
            if (!held.isEmpty()) {
                day++;
            } else {
                int size = Math.min(day, days - used);
                pieces.add(size);
                used += size;
            }
        }
        return pieces.size() - 1;
    }
}
