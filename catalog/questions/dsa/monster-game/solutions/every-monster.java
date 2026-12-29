import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countMonsters(int levels, int modulus) {
        List<Integer> current = new ArrayList<>(List.of(2));  // the power of every monster in the level before
        long total = 1;
        for (int level = 2; level <= levels; level++) {
            List<Integer> following = new ArrayList<>();  // the power of every monster in this level
            for (int power : current) {
                int produced = (power * power + 1) % modulus;
                for (int child = 0; child < produced; child++)
                    following.add(child);
                total += produced;
            }
            current = following;
        }
        return (int) (total % modulus);
    }
}
