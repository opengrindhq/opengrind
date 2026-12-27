class Solution {
    // One square that has stopped: the ground it covers and the height of its top.
    private record Square(long left, long right, long top) {}

    public int[] fallingSquares(int[][] positions) {
        List<Square> landed = new ArrayList<>();
        long best = 0;
        int[] answer = new int[positions.length];
        for (int i = 0; i < positions.length; i++) {
            long left = positions[i][0];
            long side = positions[i][1];
            long right = left + side;
            long base = 0; // the ground, until a landed square is found beneath
            for (Square other : landed) {
                if (other.left() < right && left < other.right()) base = Math.max(base, other.top());
            }
            long top = base + side;
            landed.add(new Square(left, right, top));
            best = Math.max(best, top);
            answer[i] = (int) best;
        }
        return answer;
    }
}
