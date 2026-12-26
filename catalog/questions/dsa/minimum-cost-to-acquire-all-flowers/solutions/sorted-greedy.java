class Solution {
    public int minCost(int[] flowers) {
        int[] types = flowers.clone();
        Arrays.sort(types);
        int purchases = 0;
        int i = 0;
        while (i < types.length) {
            purchases++;
            int bought = types[i];
            int reach = bought + 4;
            while (i < types.length && types[i] <= reach) i++;
        }
        return purchases;
    }
}
