class Solution {
    public int[] stableMountains(int[] height, int threshold) {
        List<Integer> stable = new ArrayList<>();
        for (int i = 1; i < height.length; i++) {
            int front = i - 1;
            if (height[front] > threshold) stable.add(i);
        }
        int[] result = new int[stable.size()];
        for (int j = 0; j < result.length; j++) result[j] = stable.get(j);
        return result;
    }
}
