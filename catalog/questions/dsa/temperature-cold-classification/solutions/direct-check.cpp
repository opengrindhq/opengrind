#include <string>
using namespace std;

class Solution {
public:
    string classify(int temperature) {
        return temperature < 15 ? "Cold" : "Not Cold";
    }
};
