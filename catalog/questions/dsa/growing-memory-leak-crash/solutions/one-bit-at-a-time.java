class Solution {
    public int[] memLeak(int memory1, int memory2) {
        int second = 1;
        while (Math.max(memory1, memory2) >= second) {
            int stick = memory1 >= memory2 ? 1 : 2;
            int taken = 0;
            while (taken < second) {
                if (stick == 1) {
                    memory1--;
                } else {
                    memory2--;
                }
                taken++;
            }
            second++;
        }
        return new int[] {second, memory1, memory2};
    }
}
