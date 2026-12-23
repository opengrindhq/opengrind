import java.util.Arrays;

class Solution {
    public int[] jobSequencing(int[][] jobs) {
        int n = jobs.length;
        // slots[s] holds the profit of the job in slot s; 0 means the slot is free. Slot 0 stands for "no slot".
        int[] slots = new int[n + 1];
        int count = 0, total = 0;
        int[][] ordered = jobs.clone();
        Arrays.sort(ordered, (x, y) -> y[2] - x[2]);
        for (int[] job : ordered) {
            int deadline = job[1], profit = job[2];
            int slot = Math.min(deadline, n);
            while (slot > 0 && slots[slot] > 0) slot--;
            if (slot > 0) {
                slots[slot] = profit;
                count++;
                total += profit;
            }
        }
        return new int[] {count, total};
    }
}
