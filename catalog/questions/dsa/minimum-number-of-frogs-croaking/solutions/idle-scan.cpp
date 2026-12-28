#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOfFrogs(string croak_of_frogs) {
        const string letters = "croak";
        // progress[f] is how many letters of its current call frog f has printed; 0 means it is free.
        vector<int> progress;
        for (char ch : croak_of_frogs) {
            int s = (int)letters.find(ch);
            int frog = 0;
            while (frog < (int)progress.size() && progress[frog] != s) frog++;
            if (frog == (int)progress.size()) {
                if (s != 0) return -1;
                progress.push_back(0);
            }
            progress[frog] = (s + 1) % 5;
        }
        for (int p : progress) {
            if (p != 0) return -1;
        }
        return (int)progress.size();
    }
};
