import java.util.ArrayList;
import java.util.List;

class Solution {
    public int numberOfBeams(String[] bank) {
        int[] counts = new int[bank.length];
        // Every device as (row, column), from the top row down.
        List<int[]> devices = new ArrayList<>();
        for (int r = 0; r < bank.length; r++) {
            for (int c = 0; c < bank[r].length(); c++) {
                if (bank[r].charAt(c) == '1') {
                    counts[r]++;
                    devices.add(new int[] {r, c});
                }
            }
        }
        int total = 0;
        for (int a = 0; a < devices.size(); a++) {
            int r1 = devices.get(a)[0];
            List<int[]> partners = new ArrayList<>();
            for (int b = a + 1; b < devices.size(); b++) {
                int r2 = devices.get(b)[0];
                if (r1 != r2 && !blocked(counts, r1, r2)) partners.add(devices.get(b));
            }
            total += partners.size();
        }
        return total;
    }

    private boolean blocked(int[] counts, int r1, int r2) {
        for (int r = r1 + 1; r < r2; r++) {
            if (counts[r] > 0) return true;
        }
        return false;
    }
}
