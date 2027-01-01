#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string asciiToString(vector<int>& codes) {
        string pieces;
        pieces.reserve(codes.size());
        for (size_t i = 0; i < codes.size(); i++) {
            int code = codes[i];
            char ch = (char)code;
            pieces += ch;
        }
        return pieces;
    }
};
