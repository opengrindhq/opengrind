#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string asciiToString(vector<int>& codes) {
        string result;
        result.reserve(codes.size());
        for (int code : codes) {
            result += (char)code;
        }
        return result;
    }
};
