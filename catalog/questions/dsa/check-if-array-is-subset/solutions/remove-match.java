class Solution {
    public boolean isSubset(int[] arr1, int[] arr2) {
        List<Integer> pool = new ArrayList<>();  // the copies nobody has used yet
        for (int value : arr1) {
            pool.add(value);
        }
        for (int value : arr2) {
            int place = pool.indexOf(value);
            if (place == -1) {
                return false;  // no copy of this value is left
            }
            pool.remove(place);  // used: it can't match another value
        }
        return true;
    }
}
