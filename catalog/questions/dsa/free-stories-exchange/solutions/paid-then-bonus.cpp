class Solution {
public:
    int totalItems(int x, int y, int z) {
        int paid = z / y;
        return paid + paid / x;
    }
};
