using namespace std;

class Solution {
public:
    int numberOfChild(int n, int k) {
        int trip = 2 * (n - 1);
        int place = k % trip;
        return place <= n - 1 ? place : trip - place;
    }
};
