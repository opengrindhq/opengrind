class Solution {
    public int[] minCosts(int[] regular, int[] express, int expressCost) {
        int onRegular = 0;
        // Being on express at stop 0 means the switch fee is already paid.
        int onExpress = expressCost;
        int[] result = new int[regular.length + 1];
        for (int i = 0; i < regular.length; i++) {
            int switched = onRegular + expressCost;
            int newRegular = Math.min(onRegular, onExpress) + regular[i];
            int newExpress = Math.min(onExpress, switched) + express[i];
            onRegular = newRegular;
            onExpress = newExpress;
            result[i + 1] = Math.min(onRegular, onExpress);
        }
        return result;
    }
}
