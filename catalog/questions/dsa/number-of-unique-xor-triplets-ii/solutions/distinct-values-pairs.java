class Solution {
    public int countUniqueXorTriplets(int[] nums) {
        Set<Integer> values = new TreeSet<>();
        for (int x : nums) values.add(x);
        boolean[] pairs = new boolean[2048];  // values up to 1500 fit in 11 bits, so every XOR is below 2048
        for (int a : values)
            for (int b : values)
                pairs[a ^ b] = true;
        boolean[] results = new boolean[2048];
        for (int p = 0; p < 2048; p++)
            if (pairs[p])
                for (int c : values)
                    results[p ^ c] = true;
        int count = 0;
        for (boolean r : results)
            if (r) count++;
        return count;
    }
}
