/**
 * @param {number[]} src
 * @param {number[]} dst
 * @return {number}
 */
function copyBytes(src, dst) {
    let i = 0, j = 0;
    let avail = src[0], room = dst[0], copied = 0;
    while (i < src.length && j < dst.length) {
        const step = Math.min(avail, room);
        copied += step;
        avail -= step;
        room -= step;
        if (avail === 0) {
            i++;
            if (i < src.length) avail = src[i];
        }
        if (room === 0) {
            j++;
            if (j < dst.length) room = dst[j];
        }
    }
    return copied;
}
