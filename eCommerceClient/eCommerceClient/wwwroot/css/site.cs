.main - container{
display: flex;
}

.sidebar{
    width:250px;
padding: 20px;
border - right:1px solid #ddd;
}

.products{
    flex:1;
padding: 20px;
}

.product - card{
display: flex;
gap: 20px;
border: 1px solid #ddd;
    margin - bottom:15px;
padding: 15px;
    border - radius:10px;
}

.header{
    display:flex;
justify - content:space - between;
align - items:center;
padding: 20px;
background:#fff;
    border - bottom:1px solid #ddd;
}

.search{
    display:flex;
gap: 10px;
}

.footer{
    margin-top:30px;
text - align:center;
padding: 20px;
background:#f4f4f4;
}

@media(max - width:768px){

    .main - container{
        flex - direction:column;
    }

    .sidebar{
    width: 100 %;
        border - right:none;
    }

    .product - card{
        flex - direction:column;
    }
}
