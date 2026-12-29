class Solution {
    public int minUnhappiness(int[] happiness) {
        int[] line = happiness.clone(); // line[k] is the guest at slot k + 1
        int total = 0;
        for (int i = 0; i < line.length; i++) {
            total += Math.abs(line[i] - (i + 1));
        }
        for (int last = line.length - 1; last > 0; last--) {
            for (int left = 0; left < last; left++) {
                int ahead = line[left], behind = line[left + 1];
                if (ahead > behind) {
                    int slot = left + 1, nextSlot = left + 2;
                    int before = Math.abs(ahead - slot) + Math.abs(behind - nextSlot);
                    int after = Math.abs(behind - slot) + Math.abs(ahead - nextSlot);
                    line[left] = behind;
                    line[left + 1] = ahead;
                    total += after - before;
                }
            }
        }
        return total;
    }
}
