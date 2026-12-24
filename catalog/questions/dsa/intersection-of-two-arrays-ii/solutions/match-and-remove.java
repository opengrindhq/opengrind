class Solution {
    public int[] intersect(int[] nums1, int[] nums2) {
        List<Integer> pool = new ArrayList<>(); // the copies nobody has matched yet
        for (int value : nums2) pool.add(value);
        List<Integer> result = new ArrayList<>();
        for (int value : nums1) {
            int place = pool.indexOf(value);
            if (place != -1) {
                pool.remove(place); // used: it can't match another copy
                result.add(value);
            }
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
