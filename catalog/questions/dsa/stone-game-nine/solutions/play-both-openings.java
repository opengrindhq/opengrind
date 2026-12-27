import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean aliceWins(int[] stones) {
        for (int first = 2; first >= 1; first--) { // Alice opens with a stone this far over a multiple of 3
            List<List<Integer>> piles = List.of(new ArrayList<>(), new ArrayList<>(), new ArrayList<>());
            for (int value : stones) piles.get(value % 3).add(value);
            String player = "Alice", other = "Bob";
            long total = 0;
            int left = stones.length, kind = first;
            while (!piles.get(kind).isEmpty()) {
                int stone = piles.get(kind).remove(piles.get(kind).size() - 1);
                total += stone;
                left--;
                String next = other;
                other = player;
                player = next;
                int over = (int) (total % 3);
                kind = piles.get(over).isEmpty() ? 0 : over; // the one safe group, or a spare
            }
            // `player` has no safe stone. That loses only if a stone is left to take.
            if (left > 0 && player.equals("Bob")) return true;
        }
        return false;
    }
}
