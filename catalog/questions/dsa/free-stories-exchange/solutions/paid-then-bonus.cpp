class Solution {
public:
    int totalItems(int x, int y, int z) {
        int paid = z / y;
        int free = paid / x;  // only paid items earn a free one
        int total = paid + free;
        return total;
    }
};
