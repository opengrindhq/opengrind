import java.util.*;

class Solution {
    public boolean checkPowersOfThree(int n) {
        // Only powers no larger than n can be part of the sum.
        List<Integer> powers = new ArrayList<>();
        long p = 1;
        while (p <= n) {
            powers.add((int) p);
            p *= 3;
        }
        // Try every set of them, smallest sets first.
        List<Integer> chosen = new ArrayList<>();
        for (int r = 0; r <= powers.size(); r++) {
            if (trySets(powers, r, 0, chosen, n)) return true;
        }
        return false;
    }

    // Adds r more powers to chosen, from position start on, in every possible way.
    private boolean trySets(List<Integer> powers, int r, int start, List<Integer> chosen, int n) {
        if (r == 0) {
            int total = 0;
            for (int power : chosen) total += power;
            return total == n;
        }
        for (int i = start; i + r <= powers.size(); i++) {
            chosen.add(powers.get(i));
            if (trySets(powers, r - 1, i + 1, chosen, n)) return true;
            chosen.remove(chosen.size() - 1);
        }
        return false;
    }
}
