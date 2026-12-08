class Solution {
    public boolean hasTriplet(int[] arr) {
        Set<Integer> values = new HashSet<>();
        for (int x : arr) values.add(x);
        int n = arr.length;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (values.contains(arr[i] + arr[j])) return true;
        return false;
    }
}
