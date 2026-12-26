import java.util.*;

class Solution {
    public boolean isValidSerialization(String preorder) {
        List<String> items = new ArrayList<>(Arrays.asList(preorder.split(",")));
        boolean collapsed = true;
        while (collapsed && items.size() > 1) {
            collapsed = false;
            for (int i = 0; i + 2 < items.size(); i++) {
                if (!items.get(i).equals("#") && items.get(i + 1).equals("#") && items.get(i + 2).equals("#")) {
                    items.subList(i, i + 2).clear();  // a leaf becomes one empty place: its last # stays
                    collapsed = true;
                    break;
                }
            }
        }
        return items.size() == 1 && items.get(0).equals("#");
    }
}
