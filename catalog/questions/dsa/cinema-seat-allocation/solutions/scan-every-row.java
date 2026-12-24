class Solution {
    public int maxNumberOfFamilies(int n, int[][] reservedSeats) {
        Map<Integer, Set<Integer>> taken = new HashMap<>();
        for (int[] reserved : reservedSeats) {
            taken.computeIfAbsent(reserved[0], key -> new HashSet<>()).add(reserved[1]);
        }
        Set<Integer> none = new HashSet<>();
        int total = 0;
        for (int row = 1; row <= n; row++) {
            Set<Integer> seats = taken.getOrDefault(row, none);
            boolean leftFree = isFree(seats, 2);
            boolean middleFree = isFree(seats, 4);
            boolean rightFree = isFree(seats, 6);
            int groups = 0;
            if (leftFree && rightFree) {
                groups = 2;
            } else if (leftFree || middleFree || rightFree) {
                groups = 1;
            }
            total += groups;
        }
        return total;
    }

    // True when none of the four seats from first on is taken.
    private boolean isFree(Set<Integer> seats, int first) {
        for (int seat = first; seat < first + 4; seat++) {
            if (seats.contains(seat)) return false;
        }
        return true;
    }
}
