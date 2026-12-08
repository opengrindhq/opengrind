class Solution {
    public int countUniqueXorTriplets(int[] nums) {
        Set<Integer> distinct = new TreeSet<>();
        for (int x : nums) distinct.add(x);
        boolean[] pairs = new boolean[2048];
        for (int a : distinct)
            for (int b : distinct)
                pairs[a ^ b] = true;
        boolean[] results = new boolean[2048];
        for (int p = 0; p < 2048; p++)
            if (pairs[p])
                for (int c : distinct)
                    results[p ^ c] = true;
        int count = 0;
        for (boolean r : results)
            if (r) count++;
        return count;
    }
}
