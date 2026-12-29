#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToPublishComics(int comics, vector<int>& printing, int binders, int minutes) {
        int printers = printing.size();
        vector<int> printerFree(printers, 0);  // the minute each printer is free again
        vector<int> binderFree(binders, 0);    // the minute each binder is free again
        int done = 0;
        for (int j = 0; j < comics; j++) {
            // The printer that would finish this comic first. On a tie, either will do.
            int printer = 0;
            for (int i = 0; i < printers; i++) {
                if (printerFree[i] + printing[i] <= printerFree[printer] + printing[printer]) printer = i;
            }
            int began = printerFree[printer];
            int ready = began + printing[printer];
            printerFree[printer] = ready;
            // The binder that is free first.
            int binder = 0;
            for (int b = 0; b < binders; b++) {
                if (binderFree[b] < binderFree[binder]) binder = b;
            }
            int freeAt = binderFree[binder];
            int start = max(ready, freeAt);
            done = start + minutes;
            binderFree[binder] = done;
        }
        return done;
    }
};
