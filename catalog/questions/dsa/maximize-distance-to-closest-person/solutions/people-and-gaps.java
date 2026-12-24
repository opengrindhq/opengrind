class Solution {
    public int maxDistToClosest(int[] seats) {
        List<Integer> people = new ArrayList<>();
        for (int i = 0; i < seats.length; i++) {
            if (seats[i] == 1) people.add(i);
        }
        // Each end run has one person nearby, so its best seat is the one at the end of the row.
        int before = people.get(0);
        int after = seats.length - 1 - people.get(people.size() - 1);
        int best = Math.max(before, after);
        // Between two neighbouring people, the best seat is halfway.
        for (int k = 1; k < people.size(); k++) {
            int previous = people.get(k - 1), current = people.get(k);
            int gap = current - previous;
            int half = gap / 2;
            best = Math.max(best, half);
        }
        return best;
    }
}
