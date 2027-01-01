class Solution {
public:
    int rectangleArea(int length, int breadth) {
        int area = 0;
        for (int row = 0; row < length; row++) {
            for (int column = 0; column < breadth; column++) {
                area += 1;
            }
        }
        return area;
    }
};
