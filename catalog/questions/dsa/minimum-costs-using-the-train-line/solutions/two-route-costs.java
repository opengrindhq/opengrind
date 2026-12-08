class Solution {
    public int[] minCosts(int[] regular, int[] express, int expressCost) {
        int regularCost = 0;
        int expressRoute = expressCost;
        int[] result = new int[regular.length + 1];
        for (int i = 0; i < regular.length; i++) {
            int newRegular = Math.min(regularCost, expressRoute) + regular[i];
            int newExpress = Math.min(expressRoute, regularCost + expressCost) + express[i];
            regularCost = newRegular;
            expressRoute = newExpress;
            result[i + 1] = Math.min(regularCost, expressRoute);
        }
        return result;
    }
}
