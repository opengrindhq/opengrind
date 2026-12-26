class Solution {
    public int[] sortJumbled(int[] mapping, int[] nums) {
        List<Integer> out = new ArrayList<>();
        for (int x : nums) {
            long value = mapped(mapping, x);
            int k = out.size();
            // Move left past every earlier number with a larger new value; equal new values stay put.
            while (k > 0 && mapped(mapping, out.get(k - 1)) > value) k--;
            out.add(k, x);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }

    private static long mapped(int[] mapping, int x) {
        long value = 0, place = 1;
        do {
            value += mapping[x % 10] * place;
            place *= 10;
            x /= 10;
        } while (x > 0);
        return value;
    }
}
