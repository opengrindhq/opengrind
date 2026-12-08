class Solution {
    public int[] intersectionOfThree(int[] arr1, int[] arr2, int[] arr3) {
        int i = 0, j = 0, k = 0;
        List<Integer> result = new ArrayList<>();
        while (i < arr1.length && j < arr2.length && k < arr3.length) {
            int a = arr1[i], b = arr2[j], c = arr3[k];
            if (a == b && b == c) {
                result.add(a);
                i++;
                j++;
                k++;
            } else {
                // The smallest front value can't be in all three lists, so step past every list holding it.
                int smallest = Math.min(a, Math.min(b, c));
                if (a == smallest) i++;
                if (b == smallest) j++;
                if (c == smallest) k++;
            }
        }
        int[] out = new int[result.size()];
        for (int t = 0; t < out.length; t++) {
            out[t] = result.get(t);
        }
        return out;
    }
}
