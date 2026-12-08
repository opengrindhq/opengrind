/**
 * @param {number[]} flowerbed
 * @param {number} n
 * @return {boolean}
 */
function canPlaceFlowers(flowerbed, n) {
    let planted = 0;
    let prevTaken = false;
    for (let i = 0; i < flowerbed.length; i++) {
        const nextTaken = i + 1 < flowerbed.length && flowerbed[i + 1] === 1;
        if (flowerbed[i] === 0 && !prevTaken && !nextTaken) {
            planted++;
            prevTaken = true;
        } else {
            prevTaken = flowerbed[i] === 1;
        }
    }
    return planted >= n;
}
