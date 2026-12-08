using namespace std;

class Solution {
public:
    int copyBits(int n) {
        int low = n & 0x3FF;
        return (n & ~(0x3FF << 10)) | (low << 10);
    }
};
