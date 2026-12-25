#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string kthDistinct(vector<string>& arr, int k) {
        int found = 0;
        for (const string& word : arr) {
            int copies = 0;
            for (const string& other : arr) {  // reads the whole array
                if (other == word) {
                    copies++;
                }
            }
            if (copies == 1) {
                found++;
                if (found == k) {
                    return word;
                }
            }
        }
        return "";
    }
};
