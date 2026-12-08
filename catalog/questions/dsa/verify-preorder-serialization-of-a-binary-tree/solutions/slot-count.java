class Solution {
    public boolean isValidSerialization(String preorder) {
        int waiting = 1;  // the place for the root
        for (String item : preorder.split(",")) {
            if (waiting == 0) return false;  // an item with nowhere to go
            waiting--;  // this item fills one waiting place
            if (!item.equals("#")) waiting += 2;  // a real value opens places for its two children
        }
        return waiting == 0;
    }
}
